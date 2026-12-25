using Xunit;
using MathOperations;

namespace MathOperations.Tests;

public class CalculatorTests
{
    [Fact]
    public void Add_ReturnsSum()
    {
        Assert.Equal(8, Calculator.Add(3, 4));
    }

    [Fact]
    public void Subtract_ReturnsDifference()
    {
        Assert.Equal(2, Calculator.Subtract(7, 5));
    }

    [Fact]
    public void Multiply_ReturnsProduct()
    {
        Assert.Equal(24, Calculator.Multiply(6, 4));
    }

    [Fact]
    public void Divide_ReturnsQuotient()
    {
        Assert.Equal(3, Calculator.Divide(12, 4));
    }

    [Fact]
    public void Divide_ByZero_ThrowsDivideByZeroException()
    {
        Assert.Throws<DivideByZeroException>(() => Calculator.Divide(12, 0));
    }
}