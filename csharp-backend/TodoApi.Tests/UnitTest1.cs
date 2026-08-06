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

    // ── Trigonometric tests ────────────────────────────────────────────────

    [Fact]
    public void Sin_OfZero_ReturnsZero()
    {
        var math = new Math(0, 0);
        math.Sin();
        Assert.Equal(0.0, math.Result, 10);
    }

    [Fact]
    public void Sin_OfPiOverTwo_ReturnsOne()
    {
        var math = new Math(System.Math.PI / 2, 0);
        math.Sin();
        Assert.Equal(1.0, math.Result, 10);
    }

    [Fact]
    public void Cos_OfZero_ReturnsOne()
    {
        var math = new Math(0, 0);
        math.Cos();
        Assert.Equal(1.0, math.Result, 10);
    }

    [Fact]
    public void Cos_OfPi_ReturnsNegativeOne()
    {
        var math = new Math(System.Math.PI, 0);
        math.Cos();
        Assert.Equal(-1.0, math.Result, 10);
    }

    // ── Sqrt domain error tests ────────────────────────────────────────────

    [Fact]
    public void Sqrt_OfPositiveNumber_ReturnsCorrectResult()
    {
        var math = new Math(9, 0);
        math.Sqrt();
        Assert.Equal(3.0, math.Result, 10);
    }

    [Fact]
    public void Sqrt_OfNegativeNumber_ThrowsArgumentOutOfRangeException()
    {
        var math = new Math(-1, 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => math.Sqrt());
    }

    // ── Log domain error tests ─────────────────────────────────────────────

    [Fact]
    public void Log_OfPositiveNumber_ReturnsCorrectResult()
    {
        var math = new Math(System.Math.E, 0);
        math.Log();
        Assert.Equal(1.0, math.Result, 10);
    }

    [Fact]
    public void Log_OfZero_ThrowsArgumentOutOfRangeException()
    {
        var math = new Math(0, 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => math.Log());
    }

    [Fact]
    public void Log_OfNegativeNumber_ThrowsArgumentOutOfRangeException()
    {
        var math = new Math(-1, 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => math.Log());
    }

    // ── Factorial tests ────────────────────────────────────────────────────

    [Fact]
    public void Factorial_OfZero_ReturnsOne()
    {
        var math = new Math(0, 0);
        math.Factorial();
        Assert.Equal(1.0, math.Result);
    }

    [Fact]
    public void Factorial_OfFive_Returns120()
    {
        var math = new Math(5, 0);
        math.Factorial();
        Assert.Equal(120.0, math.Result);
    }

    [Fact]
    public void Factorial_OfNegativeNumber_ThrowsArgumentOutOfRangeException()
    {
        var math = new Math(-1, 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => math.Factorial());
    }
}
