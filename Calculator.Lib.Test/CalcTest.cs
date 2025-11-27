using System;

namespace Calculator.Lib.Test;

public class CalcTest
{
    private const double X = 7;
    private const double Y = 2;
    private const double Y0 = 0;
    
    [Fact]
    public void Add_Test()
    {
        var expected = X + Y;

        var actual = Calc.Add(X, Y);
        
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Div_PositiveTest()
    {
        var expected = X / Y;

        var actual = Calc.Div(X, Y);
        
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Div_NegativeTest()
    {
        Assert.Throws<DivideByZeroException>(() =>
        {
            Calc.Div(X, Y0);
        });
    }
}