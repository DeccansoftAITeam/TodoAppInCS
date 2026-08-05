using System;
using Xunit;

namespace TodoApi.Tests;

public class MyMathTests
{
    [Theory]
    [InlineData(2, 3, 5)]
    [InlineData(0, 0, 0)]
    [InlineData(-2, 3, 1)]
    [InlineData(-5, -7, -12)]
    public void Add_ReturnsExpectedResult(int a, int b, int expected)
    {
        // Act
        int result = MyMath.Add(a, b);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(42)]
    [InlineData(-42)]
    [InlineData(0)]
    public void Add_ReturnsSameValue_WhenAddingZero(int value)
    {
        int result = MyMath.Add(value, 0);
        Assert.Equal(value, result);
    }

    [Fact]
    public void Add_IntMaxPlusOne_MatchesRuntimeOverflowBehavior()
    {
        try
        {
            int expected = unchecked(int.MaxValue + 1);
            int actual = MyMath.Add(int.MaxValue, 1);
            Assert.Equal(expected, actual);
        }
        catch (OverflowException)
        {
            Assert.Throws<OverflowException>(() => MyMath.Add(int.MaxValue, 1));
        }
    }

    [Theory]
    [InlineData(10, 4, 6)]
    [InlineData(4, 10, -6)]
    [InlineData(0, 0, 0)]
    [InlineData(-5, -2, -3)]
    public void Subtract_ReturnsExpectedResult(int a, int b, int expected)
    {
        // Act
        int result = MyMath.Subtract(a, b);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(42)]
    [InlineData(-42)]
    [InlineData(0)]
    public void Subtract_ReturnsSameValue_WhenSubtractingZero(int value)
    {
        int result = MyMath.Subtract(value, 0);
        Assert.Equal(value, result);
    }

    [Fact]
    public void Subtract_IntMinMinusOne_MatchesRuntimeOverflowBehavior()
    {
        try
        {
            int expected = unchecked(int.MinValue - 1);
            int actual = MyMath.Subtract(int.MinValue, 1);
            Assert.Equal(expected, actual);
        }
        catch (OverflowException)
        {
            Assert.Throws<OverflowException>(() => MyMath.Subtract(int.MinValue, 1));
        }
    }

    [Theory]
    [InlineData(3, 4, 12)]
    [InlineData(-3, 4, -12)]
    [InlineData(3, -4, -12)]
    [InlineData(-3, -4, 12)]
    [InlineData(0, 99, 0)]
    [InlineData(99, 0, 0)]
    public void Multiply_ReturnsExpectedResult(int a, int b, int expected)
    {
        // Act
        int result = MyMath.Multiply(a, b);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(42)]
    [InlineData(-42)]
    [InlineData(0)]
    public void Multiply_ReturnsSameValue_WhenMultiplierIsOne(int value)
    {
        int result = MyMath.Multiply(value, 1);
        Assert.Equal(value, result);
    }

    [Fact]
    public void Multiply_IntMaxTimesTwo_MatchesRuntimeOverflowBehavior()
    {
        try
        {
            int expected = unchecked(int.MaxValue * 2);
            int actual = MyMath.Multiply(int.MaxValue, 2);
            Assert.Equal(expected, actual);
        }
        catch (OverflowException)
        {
            Assert.Throws<OverflowException>(() => MyMath.Multiply(int.MaxValue, 2));
        }
    }

    [Fact]
    public void Divide_ReturnsQuotient_WhenBothOperandsArePositive()
    {
        // Arrange
        int a = 10;
        int b = 2;

        // Act
        int result = MyMath.Divide(a, b);

        // Assert
        Assert.Equal(5, result);
    }

    [Fact]
    public void Divide_ReturnsZero_WhenDividendIsZero()
    {
        // Arrange
        int a = 0;
        int b = 5;

        // Act
        int result = MyMath.Divide(a, b);

        // Assert
        Assert.Equal(0, result);
    }

    [Theory]
    [InlineData(-10, 2, -5)]
    [InlineData(10, -2, -5)]
    [InlineData(-10, -2, 5)]
    public void Divide_ReturnsExpectedSignAndValue_ForNegativeOperandCombinations(int a, int b, int expected)
    {
        // Act
        int result = MyMath.Divide(a, b);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(7, 2, 3)]
    [InlineData(-7, 2, -3)]
    [InlineData(7, -2, -3)]
    [InlineData(-7, -2, 3)]
    public void Divide_PerformsIntegerDivision_TruncatingTowardZero(int a, int b, int expected)
    {
        // Act
        int result = MyMath.Divide(a, b);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(42)]
    [InlineData(-42)]
    [InlineData(0)]
    [InlineData(int.MaxValue)]
    [InlineData(int.MinValue)]
    public void Divide_ReturnsSameValue_WhenDivisorIsOne(int value)
    {
        int result = MyMath.Divide(value, 1);
        Assert.Equal(value, result);
    }

    [Fact]
    public void Divide_ThrowsDivideByZeroException_WhenDivisorIsZero()
    {
        // Arrange
        int a = 10;
        int b = 0;

        // Act + Assert
        Assert.Throws<DivideByZeroException>(() => MyMath.Divide(a, b));
    }

    [Fact]
    public void Divide_ThrowsDivideByZeroException_WithExpectedMessage()
    {
        // Arrange
        int a = 10;
        int b = 0;

        // Act
        var exception = Assert.Throws<DivideByZeroException>(() => MyMath.Divide(a, b));

        // Assert
        Assert.Equal("Cannot divide by zero.", exception.Message);
    }
}
