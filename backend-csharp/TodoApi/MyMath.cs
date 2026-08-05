public class MyMath
{
    /// <summary>
    /// Returns the sum of two integers.
    /// </summary>
    /// <param name="a">The first addend.</param>
    /// <param name="b">The second addend.</param>
    /// <returns>The result of a + b.</returns>
    public static int Add(int a, int b)
    {
        return a + b;
    }

    /// <summary>
    /// Returns the result of subtracting the second integer from the first.
    /// </summary>
    /// <param name="a">The value to subtract from.</param>
    /// <param name="b">The value to subtract.</param>
    /// <returns>The result of a - b.</returns>
    public static int Subtract(int a, int b)
    {
        return a - b;       
    }

    /// <summary>
    /// Returns the product of two integers.
    /// </summary>
    /// <param name="a">The first factor.</param>
    /// <param name="b">The second factor.</param>
    /// <returns>The result of a * b.</returns>
    public static int Multiply(int a, int b)
    {
        return a * b;
    }

    /// <summary>
    /// Divides the first integer by the second using integer division.
    /// </summary>
    /// <param name="a">The dividend.</param>
    /// <param name="b">The divisor.</param>
    /// <returns>The integer quotient of a / b.</returns>
    /// <exception cref="DivideByZeroException">
    /// Thrown when <paramref name="b"/> is zero.
    /// </exception>
    public static int Divide(int a, int b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Cannot divide by zero.");
        }
        return a / b;
    }
}