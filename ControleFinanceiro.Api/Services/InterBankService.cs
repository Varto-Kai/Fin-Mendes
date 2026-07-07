using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Text;

namespace ControleFinanceiro.Api.Services;

public class InterBankService
{
    private readonly HttpClient _httpClient;

    public InterBankService()
    {
        var handler = new HttpClientHandler();

        try 
        {
            // O jeito moderno e seguro do .NET 10 para carregar certificados .pfx
            var certificado = X509CertificateLoader.LoadPkcs12FromFile("Certificates/seu-certificado-inter.pfx", "senha-do-certificado");
            handler.ClientCertificates.Add(certificado);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Aviso] Certificado não encontrado. O mTLS falhará em chamadas reais: {ex.Message}");
        }

        _httpClient = new HttpClient(handler);
        _httpClient.BaseAddress = new Uri("https://cdpj.partners.bancointer.com.br"); 
    }

    public async Task<string> ObterTokenAsync(string clientId, string clientSecret)
    {
        var requestData = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("client_id", clientId),
            new KeyValuePair<string, string>("client_secret", clientSecret),
            new KeyValuePair<string, string>("grant_type", "client_credentials"),
            new KeyValuePair<string, string>("scope", "extrato.read webhook.read webhook.write")
        });

        var response = await _httpClient.PostAsync("/oauth/v2/token", requestData);

        if (!response.IsSuccessStatusCode)
        {
            var erro = await response.Content.ReadAsStringAsync();
            throw new Exception($"Falha ao obter token do Inter: {erro}");
        }

        return await response.Content.ReadAsStringAsync(); 
    }
}