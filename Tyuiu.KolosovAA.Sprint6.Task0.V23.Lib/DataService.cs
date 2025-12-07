using System;

namespace DataService
{
    public class MathCalculator
    {
        public static double CalculateExpression(double x)
        {
            if (x <= -1 || x <= -2)
                throw new ArgumentException("Значение x приводит к недопустимому аргументу логарифма");

            return Math.Log((x + 1) / (x + 2));
        }

        public static string FormatResult(double x, int decimals = 3)
        {
            double result = CalculateExpression(x);
            return Math.Round(result, decimals).ToString($"F{decimals}");
        }
    }
}