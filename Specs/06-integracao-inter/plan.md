# Plan — Módulo 6: Integração Banco Inter (mTLS)

## Decisão de escopo
Configuração segura (certificado + credenciais) + implementação do registro de webhook via API,
consistente com o modelo reativo já usado no Mercado Pago (Módulo 5).

## Estrutura de arquivos
```
ControleFinanceiro.Api/
├── .gitignore                              # CRIAR: Certificates/*.pfx
├── Certificates/
│   └── certificado-inter.pfx               # (arquivo real, nunca commitado)
├── Services/
│   └── InterBankService.cs                 # ALTERAR: config via IConfiguration, novo método
│                                            #   RegistrarWebhookAsync
└── Controllers/
    └── InterAdminController.cs             # CRIAR: endpoint administrativo
```

## Mudanças de código

### `InterBankService.cs`
```csharp
public class InterBankService
{
    private readonly HttpClient _httpClient;
    private readonly string _clientId;
    private readonly string _clientSecret;

    public InterBankService(IConfiguration configuration)
    {
        var handler = new HttpClientHandler();

        var certFileName = configuration["Inter:CertificateFileName"];
        var certPassword = configuration["Inter:CertificatePassword"];

        try
        {
            var certificado = X509CertificateLoader.LoadPkcs12FromFile(
                $"Certificates/{certFileName}", certPassword);
            handler.ClientCertificates.Add(certificado);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Aviso] Certificado não encontrado. O mTLS falhará em chamadas reais: {ex.Message}");
        }

        _httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://cdpj.partners.bancointer.com.br")
        };

        _clientId = configuration["Inter:ClientId"] ?? "";
        _clientSecret = configuration["Inter:ClientSecret"] ?? "";
    }

    public async Task<string> ObterTokenAsync()
    {
        var requestData = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("client_id", _clientId),
            new KeyValuePair<string, string>("client_secret", _clientSecret),
            new KeyValuePair<string, string>("grant_type", "client_credentials"),
            new KeyValuePair<string, string>("scope", "extrato.read webhook.read webhook.write")
        });

        var response = await _httpClient.PostAsync("/oauth/v2/token", requestData);
        if (!response.IsSuccessStatusCode)
        {
            var erro = await response.Content.ReadAsStringAsync();
            throw new Exception($"Falha ao obter token do Inter: {erro}");
        }

        // NOTA: extrair access_token do JSON de resposta (hoje retorna string crua) —
        // ajustar para retornar apenas o token, não o corpo inteiro.
        return await response.Content.ReadAsStringAsync();
    }

    // Endpoint/verbo/corpo a confirmar na documentação oficial da API Pix do Inter (v2/v3)
    // no momento da implementação.
    public async Task RegistrarWebhookAsync(string webhookUrl, string chavePix)
    {
        var token = await ObterTokenAsync(); // ajustar após extrair access_token corretamente
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var body = new { webhookUrl };
        // PUT /pix/v2/webhook/{chavePix}  <-- confirmar rota exata na doc oficial vigente
        var response = await _httpClient.PutAsJsonAsync($"/pix/v2/webhook/{chavePix}", body);

        if (!response.IsSuccessStatusCode)
        {
            var erro = await response.Content.ReadAsStringAsync();
            throw new Exception($"Falha ao registrar webhook no Inter: {erro}");
        }
    }
}
```

### `InterAdminController.cs` (novo)
```csharp
[ApiController]
[Route("api/inter")]
public class InterAdminController : ControllerBase
{
    private readonly InterBankService _interBankService;

    public InterAdminController(InterBankService interBankService)
    {
        _interBankService = interBankService;
    }

    public record RegistrarWebhookRequest(string WebhookUrl, string ChavePix);

    [HttpPost("registrar-webhook")]
    public async Task<IActionResult> RegistrarWebhook([FromBody] RegistrarWebhookRequest request)
    {
        try
        {
            await _interBankService.RegistrarWebhookAsync(request.WebhookUrl, request.ChavePix);
            return Ok(new { Mensagem = "Webhook registrado com sucesso no Banco Inter." });
        }
        catch (Exception ex)
        {
            return StatusCode(502, $"Falha ao registrar webhook: {ex.Message}");
        }
    }
}
```

## Configuração local necessária (fora do código)
```bash
dotnet user-secrets set "Inter:ClientId" "SEU_CLIENT_ID" --project ControleFinanceiro.Api
dotnet user-secrets set "Inter:ClientSecret" "SEU_CLIENT_SECRET" --project ControleFinanceiro.Api
dotnet user-secrets set "Inter:CertificateFileName" "certificado-inter.pfx" --project ControleFinanceiro.Api
dotnet user-secrets set "Inter:CertificatePassword" "SENHA_REAL_DO_PFX" --project ControleFinanceiro.Api
```

## Dependências
Nenhum pacote novo — `System.Security.Cryptography.X509Certificates` já em uso.

## Riscos
| Risco | Mitigação |
|---|---|
| `ObterTokenAsync` retorna corpo cru, não o `access_token` isolado — precisa de parsing JSON | Ajustar durante implementação (T6.x), similar ao parsing feito no Módulo 5 |
| Endpoint de registro de webhook do Inter pode ter mudado de contrato desde o treinamento deste agente | Confirmar contra doc oficial vigente antes de implementar (nota já no `spec.md`) |
| Certificado real ainda não obtido | Bloqueia testes reais até o usuário emitir o certificado no Internet Banking PJ |
