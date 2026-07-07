namespace ControleFinanceiro.Api.Models;

public class PixWebhookPayload
{
    public string transacao_id { get; set; } = string.Empty;
    public DateTime data_hora { get; set; }
    public decimal valor { get; set; }
    public string tipo { get; set; } = string.Empty;
    public string descricao { get; set; } = string.Empty;
    public string chave_recebedor { get; set; } = string.Empty;
}