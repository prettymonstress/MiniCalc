using Xunit;

public class MiniCalcTests
{
    [Fact]
    public void Simple_sum()
    {
        var calc = new MiniCalc();
        Assert.Equal(2, calc.Add("1,2,3"));
    }

    [Fact]
    public void Handles_spaces()
    {
        var calc = new MiniCalc();

        Assert.Equal(2, calc.Add("1, 2, 3"));
    }
}