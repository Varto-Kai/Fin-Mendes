namespace ControleFinanceiro.Api.Models;

public class BudgetRequest
{
    public decimal Income { get; set; }
    public decimal FixedCosts { get; set; }
    public int DaysLeft { get; set; }
}