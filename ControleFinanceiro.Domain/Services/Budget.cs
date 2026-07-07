namespace ControleFinanceiro.Domain;
public class Budget
{
    public BudgetResult Calculate(decimal income, decimal fixedCosts, int daysLeft)
    {
        decimal available = income - fixedCosts;
        
        return new BudgetResult
        {
            Available = available,
            DailyLimit = available / daysLeft
        };
    }
}