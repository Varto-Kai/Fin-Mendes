using Xunit;

// A classe precisa ser public
public class TrackerTests
{
    // O [Fact] fica aqui, colado no método!
    [Fact]
    public void Process_OverLimit_Alerts()
    {
        // Arrange
        var wallet = new Wallet 
        {
            DailyLimit = 100.00m,
            DailySpent = 0.00m,
            ProjectedBalance = 500.00m
        };
        
        var pix = new Pix 
        { 
            Amount = 150.00m, 
            Category = "Alimentação" 
        };

        var tracker = new Tracker(wallet);

        // Act
        var result = tracker.Process(pix);

        // Assert
        Assert.Equal(150.00m, result.DailySpent);
        Assert.Equal(50.00m, result.Overspent);
        Assert.Equal(450.00m, result.NewBalance);
        Assert.True(result.AlertTriggered);
    }
}