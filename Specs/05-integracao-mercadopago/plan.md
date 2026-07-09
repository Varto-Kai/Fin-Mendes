# Plan — Módulo 5: Integração Mercado Pago

## Decisão de escopo
Substituição completa do mock por integração real, incluindo segurança (token + assinatura) e regra de
status do pagamento. Escopo mais amplo que os módulos anteriores porque envolve dinheiro real.

## Estrutura de arquivos
```
ControleFinanceiro.Api/
├── Program.cs                              # ALTERAR: nenhuma mudança estrutural, MercadoPagoService
│                                            #   continua registrado como Singleton, mas agora recebe
│                                            #   IConfiguration via injeção padrão do .NET
├── Services/
│   └── MercadoPagoService.cs               # ALTERAR: token via config, retorno tipado, novo método
│                                            #   de validação de assinatura
└── Controllers/
    └── WebhooksController.cs               # ALTERAR: chamar consulta real + validar assinatura
```

## Mudanças de código

### `MercadoPagoService.cs`
```csharp
public class MercadoPagoService
{
    private readonly HttpClient _httpClient;
    private readonly string _webhookSecret;

    public MercadoPagoService(IConfiguration configuration)
    {
        _httpClient = new HttpClient { BaseAddress = new Uri("https://api.mercadopago.com") };
        var accessToken = configuration["MercadoPago:AccessToken"];
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", accessToken);
        _webhookSecret = configuration["MercadoPago:WebhookSecret"] ?? "";
    }

    public async Task<MercadoPagoPaymentResult> ConsultarPagamentoAsync(long paymentId)
    {
        var response = await _httpClient.GetAsync($"/v1/payments/{paymentId}");
        if (!response.IsSuccessStatusCode)
        {
            var erro = await response.Content.ReadAsStringAsync();
            throw new Exception($"Falha ao consultar Mercado Pago: {erro}");
        }

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        var amount = root.GetProperty("transaction_amount").GetDecimal();
        var description = root.TryGetProperty("description", out var descProp)
            ? descProp.GetString() ?? $"Mercado Pago Pagamento {paymentId}"
            : $"Mercado Pago Pagamento {paymentId}";
        var status = root.GetProperty("status").GetString() ?? "unknown";

        return new MercadoPagoPaymentResult(amount, description, status);
    }

    // Validação de assinatura — algoritmo a confirmar contra a doc oficial vigente no momento da
    // implementação (mercadopago.com.br/developers → Webhooks → Assinatura)
    public bool ValidarAssinatura(string xSignature, string xRequestId, string dataId)
    {
        // Esqueleto: extrair "ts" e "v1" de xSignature, montar manifest, calcular HMAC-SHA256
        // com _webhookSecret, comparar com "v1". Implementar conforme doc oficial.
        throw new NotImplementedException("Implementar conforme doc oficial do Mercado Pago");
    }
}

public record MercadoPagoPaymentResult(decimal Amount, string Description, string Status);
```

### `WebhooksController.cs` — trecho do branch `mercadopago`
```csharp
else if (banco.ToLower() == "mercadopago")
{
    var xSignature = Request.Headers["x-signature"].ToString();
    var xRequestId = Request.Headers["x-request-id"].ToString();
    var idPagamento = payload.GetProperty("data").GetProperty("id").GetString();

    if (!_mercadoPagoService.ValidarAssinatura(xSignature, xRequestId, idPagamento))
        return Unauthorized("Assinatura do webhook inválida.");

    MercadoPagoPaymentResult resultado;
    try
    {
        resultado = await _mercadoPagoService.ConsultarPagamentoAsync(long.Parse(idPagamento));
    }
    catch (Exception ex)
    {
        return StatusCode(502, $"Falha ao consultar Mercado Pago: {ex.Message}");
    }

    if (resultado.Status != "approved")
        return Ok(new { Mensagem = $"Pagamento {idPagamento} com status '{resultado.Status}', não processado." });

    valorCobrado = resultado.Amount;
    descricaoDaCompra = $"Mercado Pago: {resultado.Description}";
}
```

## Configuração local necessária (fora do código)
```bash
dotnet user-secrets set "MercadoPago:AccessToken" "SEU_NOVO_TOKEN" --project ControleFinanceiro.Api
dotnet user-secrets set "MercadoPago:WebhookSecret" "SUA_CHAVE_SECRETA" --project ControleFinanceiro.Api
```

## Dependências
Nenhum pacote novo — `System.Text.Json` e `System.Security.Cryptography` (para o HMAC da assinatura)
já fazem parte do BCL.

## Riscos
| Risco | Mitigação |
|---|---|
| Algoritmo de assinatura implementado incorretamente rejeita webhooks legítimos | Testar com um Pix real de centavos antes de considerar concluído (T5.x já prevê isso) |
| `transaction_amount` pode não vir como decimal exato dependendo da moeda/formatação da API | Confirmar tipo real do campo na resposta ao implementar; ajustar parsing se necessário |
| Chave secreta do webhook também é credencial sensível | Mesma proteção via `user-secrets`, nunca no `appsettings.json` |
