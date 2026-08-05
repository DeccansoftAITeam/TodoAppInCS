using MathCalc = TodoApi.Math;

namespace TodoApi.Tests;

/// <summary>Unit tests for calculator operations.</summary>
public class MathTests
{
    [Fact]
    public void Add_ReturnsSumOfOperands()
    {
        var math = new Math(3, 4);
        math.Add();
        Assert.Equal(7, math.Result);
    }

    [Fact]
    public void Add_WithNegativeNumbers_ReturnsExpectedSum()
    {
        var math = new Math(-5, 3);
        math.Add();
        Assert.Equal(-2, math.Result);
    }

    [Fact]
    public void Subtract_ReturnsDifferenceOfOperands()
    {
        var math = new Math(10, 4);
        math.Subtract();
        Assert.Equal(6, math.Result);
    }

    [Fact]
    public void Subtract_WithNegativeNumbers_ReturnsExpectedDifference()
    {
        var math = new Math(2, -7);
        math.Subtract();
        Assert.Equal(9, math.Result);
    }

    [Fact]
    public void Multiply_ReturnsProductOfOperands()
    {
        var math = new Math(3, 5);
        math.Multiply();
        Assert.Equal(15, math.Result);
    }

    [Fact]
    public void Multiply_ByZero_ReturnsZero()
    {
        var math = new Math(42, 0);
        math.Multiply();
        Assert.Equal(0, math.Result);
    }

    [Fact]
    public void Divide_ReturnsQuotientOfOperands()
    {
        var math = new Math(10, 2);
        math.Divide();
        Assert.Equal(5, math.Result);
    }

    [Fact]
    public void Divide_WithNegativeNumbers_ReturnsExpectedQuotient()
    {
        var math = new Math(-12, 3);
        math.Divide();
        Assert.Equal(-4, math.Result);
    }

    [Fact]
    public void Divide_WithRemainder_ReturnsDecimalResult()
    {
        var math = new Math(7, 2);
        math.Divide();
        Assert.Equal(3.5, math.Result);
    }

    [Fact]
    public void Divide_ByZero_ThrowsDivideByZeroException()
    {
        var math = new Math(10, 0);
        Assert.Throws<DivideByZeroException>(() => math.Divide());
    }

    [Fact]
    public void DefaultConstructor_SetsOperandsAndResultToZero()
    {
        var math = new Math();
        Assert.Equal(0, math.Operand1);
        Assert.Equal(0, math.Operand2);
        Assert.Equal(0, math.Result);
    }
}
