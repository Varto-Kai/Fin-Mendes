using Xunit;

// A classe precisa ser public
public class BudgetTests
{
    // O [Fact] fica aqui, colado no método!
    [Fact]
    public void Calculate_GeneratesLimits()
    {
        // Arrange
        decimal income = 5000.00m;
        decimal fixedCosts = 2000.00m;
        int daysLeft = 30;
        
        var budget = new Budget();

        // Act
        var result = budget.Calculate(income, fixedCosts, daysLeft);

        // Assert
        Assert.Equal(3000.00m, result.Available);
        Assert.Equal(100.00m, result.DailyLimit);
    }
}