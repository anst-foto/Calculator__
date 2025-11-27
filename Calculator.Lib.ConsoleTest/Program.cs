using System;
using Calculator.Lib;

try
{
    var x = 7;
    var y = 2;
    var y0 = 0;

    var result = Calc.Add(x, y);
    Console.WriteLine($"{x} + {y} = {result}");

    result = Calc.Div(x, y);
    Console.WriteLine($"{x} / {y} = {result}");
    
    result = Calc.Div(x, y0);
    Console.WriteLine($"{x} / {y0} = {result}");
}
catch (DivideByZeroException)
{
    Console.ForegroundColor = ConsoleColor.DarkRed;
    Console.WriteLine("Делить на ноль нельзя");
    Console.ResetColor();
}