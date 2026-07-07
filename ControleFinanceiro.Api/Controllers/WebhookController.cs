using System.Text.Json; // Necessário para ler qualquer JSON dinamicamente
using Microsoft.AspNetCore.Mvc;
using ControleFinanceiro.Api.Data;
using ControleFinanceiro.Domain;
using ControleFinanceiro.Api.Services;

namespace ControleFinanceiro.Api.Controllers;

[ApiController]
[Route("api/webhooks/{banco}")]
public class WebhooksController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly MercadoPagoService _mercadoPagoService;

    // Injetamos o Banco de Dados e o Serviço do Mercado Pago
    public WebhooksController(AppDbContext context, MercadoPagoService mercadoPagoService)
    {
        _context = context;
        _mercadoPagoService = mercadoPagoService;
    }

    // Agora o método é 'async' porque a consulta ao Mercado Pago exige tempo de rede
    [HttpPost("pix")]
    public async Task<IActionResult> ReceberPix(string banco, [FromBody] JsonElement payload)
    {
        decimal valorCobrado = 0;
        string descricaoDaCompra = "";

        // ==========================================
        // 1. TRADUTOR DE PAYLOADS (FACTORY)
        // ==========================================
        if (banco.ToLower() == "inter")
        {
            // O Inter manda o valor pronto
            if (payload.GetProperty("tipo").GetString() != "DEBITO")
                return BadRequest("Apenas transações de débito são processadas.");

            valorCobrado = payload.GetProperty("valor").GetDecimal();
            descricaoDaCompra = $"Inter: {payload.GetProperty("descricao").GetString()}";
        }
        else if (banco.ToLower() == "mercadopago")
        {
            // O Mercado Pago manda só o ID do pagamento
            var idPagamento = payload.GetProperty("data").GetProperty("id").GetString();

            // Aqui você usaria o _mercadoPagoService para consultar o valor real.
            // Ex: var dados = await _mercadoPagoService.ConsultarPagamentoAsync(long.Parse(idPagamento));
            
            // ATENÇÃO: Como você ainda não tem a chave real do MP, vamos simular que 
            // a consulta retornou R$ 45,50 para o teste não quebrar:
            valorCobrado = 45.50m; 
            descricaoDaCompra = $"Mercado Pago (ID: {idPagamento})";
        }
        else
        {
            return BadRequest($"O banco '{banco}' não está integrado ao nosso sistema.");
        }

        // ==========================================
        // 2. O NOSSO DOMÍNIO (Permanece Intacto!)
        // ==========================================
        var pix = new Pix 
        { 
            Amount = valorCobrado, 
            Category = descricaoDaCompra 
        };

        var wallet = _context.Wallets.FirstOrDefault() ?? new Wallet 
        { 
            DailyLimit = 100.00m, DailySpent = 0.00m, ProjectedBalance = 500.00m 
        };

        if (wallet.Id == 0) _context.Wallets.Add(wallet);

        var tracker = new Tracker(wallet);
        var result = tracker.Process(pix);

        _context.Pixes.Add(pix);
        await _context.SaveChangesAsync(); 

        return Ok(new 
        {
            Mensagem = $"Pix salvo no banco via {banco.ToUpper()}",
            Descricao = descricaoDaCompra,
            AlertaGerado = result.AlertTriggered,
            NovoGastoDiario = result.DailySpent
        });
    }
}