namespace ControleFinanceiro.Domain;
public class Wallet 
{
    public int Id { get; set; } // Adicionado
    public decimal DailyLimit { get; set; }
    public decimal DailySpent { get; set; }
    public decimal ProjectedBalance { get; set; }
}