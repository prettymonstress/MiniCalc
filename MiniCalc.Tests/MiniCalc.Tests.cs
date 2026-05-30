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

    [Fact]
    public void Empty_string_returns_zero()
    {
        var calc = new MiniCalc();
        Assert.Equal(0, calc.Add(" "));
    }
    [Fact]
    public void Empty_value_between_commas_is_ignored()
    {
        var calc = new MiniCalc();
        Assert.Equal(4, calc.Add("2, ,6"));
    }

    [Fact]
    public void Add_WithNoSpaces_ReturnsAverage()
    {
        var calc = new MiniCalc();
        Assert.Equal(2, calc.Add("1,2,3"));
    }

    [Fact]
    public void Add_WithSpacesAfterComma_DoesNotThrow()
    {
        var calc = new MiniCalc();
        var exception = Record.Exception(() => calc.Add("1, 2, 3"));
        Assert.Null(exception);
    }

    [Fact]
    public void Add_WithSpacesAfterComma_ReturnsCorrectResult()
    {
        var calc = new MiniCalc();
        Assert.Equal(2, calc.Add("1, 2, 3"));
    }

    [Fact]
    public void Add_WithSpacesBeforeAndAfterComma_ReturnsCorrectResult()
    {
        var calc = new MiniCalc();
        Assert.Equal(2, calc.Add("1 , 2 , 3"));
    }

    [Fact]
    public void Add_WithLeadingAndTrailingSpaces_ReturnsCorrectResult()
    {
        var calc = new MiniCalc();
        Assert.Equal(5, calc.Add(" 5 "));
    }

    [Fact]
    public void Add_SingleNumber_ReturnsThatNumber()
    {
        var calc = new MiniCalc();
        Assert.Equal(7, calc.Add("7"));
    }

    [Fact]
    public void Add_TwoNumbers_ReturnsAverage()
    {
        var calc = new MiniCalc();
        Assert.Equal(3, calc.Add("2,4"));
    }

    [Fact]
    public void Add_WithMultipleSpaces_ReturnsCorrectResult()
    {
        var calc = new MiniCalc();
        Assert.Equal(2, calc.Add("1,   2,   3"));
    }

    [Fact]
    public void Add_WithTabCharacters_ReturnsCorrectResult()
    {
        var calc = new MiniCalc();
        Assert.Equal(2, calc.Add("1,\t2,\t3"));
    }

    [Fact]
    public void Add_LargerNumbers_ReturnsCorrectAverage()
    {
        var calc = new MiniCalc();
        Assert.Equal(50, calc.Add("10, 50, 90"));
    }

    [Fact]
    public void Add_AllSameNumbers_ReturnsThatNumber()
    {
        var calc = new MiniCalc();
        Assert.Equal(5, calc.Add("5, 5, 5"));
    }

    [Fact]
    public void Add_ReturnType_IsFloat()
    {
        var calc = new MiniCalc();
        float result = calc.Add("1, 2");
        Assert.IsType<float>(result);
    }

}