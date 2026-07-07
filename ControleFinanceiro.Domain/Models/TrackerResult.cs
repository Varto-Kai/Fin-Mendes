namespace ControleFinanceiro.Domain;
public class TrackerResult
{
    public decimal DailySpent { get; set; }
    public decimal Overspent { get; set; }
    public decimal NewBalance { get; set; }
    public bool AlertTriggered { get; set; }
}