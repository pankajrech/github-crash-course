namespace MathOperations;

public static class Calculator
{
    public static double Add(double first, double second) => first + second;

    public static double Subtract(double first, double second) => first - second;

    public static double Multiply(double first, double second) => first * second;

    public static double Divide(double first, double second)
    {
        if (second == 0)
        {
            throw new DivideByZeroException("The divisor cannot be zero.");
        }

        return first / second;
    }
}