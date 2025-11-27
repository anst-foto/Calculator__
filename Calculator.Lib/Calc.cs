using System;

namespace Calculator.Lib;

public static class Calc
{
    public static double Add(double x, double y)
        => x + y;

    public static double Div(double x, double y)
    {
        if (y == 0) throw new DivideByZeroException();

        return x / y;
    }
}