using System.Net.Http.Headers;

namespace ControleFinanceiro.Api.Services;

public class MercadoPagoService
{
    private readonly HttpClient _httpClient;

    public MercadoPagoService()
    {
        _httpClient = new HttpClient();
        
        // URL base oficial do Mercado Pago
        _httpClient.BaseAddress = new Uri("https://api.mercadopago.com");

        // Aqui você colocará o seu Access Token de Produção gerado no painel do MP
        var accessToken = "APP_USR-544816362185990-060821-acec9f65174185d45f5249d0f3a76ae6-3459078463"; 
        
        // Configura o cabeçalho de autenticação padrão (Bearer Token)
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
    }

    // Exemplo de método: O MP manda um Webhook só com o ID do pagamento. 
    // Seu sistema precisa ir lá perguntar: "Que pagamento é esse ID 12345?"
    public async Task<string> ConsultarPagamentoAsync(long paymentId)
    {
        var response = await _httpClient.GetAsync($"/v1/payments/{paymentId}");

        if (!response.IsSuccessStatusCode)
        {
            var erro = await response.Content.ReadAsStringAsync();
            throw new Exception($"Falha ao consultar Mercado Pago: {erro}");
        }

        return await response.Content.ReadAsStringAsync();
    }
}