namespace ControleFinanceiro.Domain;
public class Tracker
{
    private readonly Wallet _wallet;

    public Tracker(Wallet wallet)
    {
        _wallet = wallet;
    }

    public TrackerResult Process(Pix pix)
    {
        decimal newSpent = _wallet.DailySpent + pix.Amount;
        decimal overspent = 0;
        decimal newBalance = _wallet.ProjectedBalance;
        bool alert = false;

        if (newSpent > _wallet.DailyLimit)
        {
            overspent = newSpent - _wallet.DailyLimit;
            newBalance -= overspent; // Reduz a prospecção futura
            alert = true;
        }

        return new TrackerResult
        {
            DailySpent = newSpent,
            Overspent = overspent,
            NewBalance = newBalance,
            AlertTriggered = alert
        };
    }
}