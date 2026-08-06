
namespace TodoApi;

/// <summary>Simple calculator-style helper used by tests.</summary>
public class Math
{
    /// <summary>First operand for operations.</summary>
    public double Operand1 { get; set; }
    /// <summary>Second operand for operations.</summary>
    public double Operand2 { get; set; }
    /// <summary>Result of the last operation.</summary>
    public double Result { get; set; }

    /// <summary>Initializes operands and result to zero.</summary>
    public Math()
    {
        Operand1 = 0;
        Operand2 = 0;
        Result = 0;
    }
    /// <summary>Initializes operands with supplied values.</summary>
    public Math(double operand1, double operand2)
    {
        Operand1 = operand1;
        Operand2 = operand2;
        Result = 0;
    }

    /// <summary>Adds operands and stores the result.</summary>
    public void Add()
    {
        Result = Operand1 + Operand2;
    }

    /// <summary>Subtracts the second operand from the first operand.</summary>
    public void Subtract()
    {
        Result = Operand1 - Operand2;
    }

    /// <summary>Multiplies both operands and stores the result.</summary>
    public void Multiply()
    {
        Result = Operand1 * Operand2;
    }

    /// <summary>Divides the first operand by the second operand.</summary>
    public void Divide()
    {
        if (Operand2 != 0)
        {
            Result = Operand1 / Operand2;
        }
        else
        {
            throw new DivideByZeroException("Cannot divide by zero.");
        }
    }

    // ── Trigonometric methods (angles in radians) ──────────────────────────

    /// <summary>Computes the sine of Operand1 (in radians) and stores it in <see cref="Result"/>.</summary>
    /// <remarks>The angle must be expressed in radians. Use <see cref="DegreesToRadians"/> to convert first if needed.</remarks>
    public void Sin()
    {
        Result = System.Math.Sin(Operand1);
    }

    /// <summary>Computes the cosine of Operand1 (in radians) and stores it in <see cref="Result"/>.</summary>
    /// <remarks>The angle must be expressed in radians. Use <see cref="DegreesToRadians"/> to convert first if needed.</remarks>
    public void Cos()
    {
        Result = System.Math.Cos(Operand1);
    }

    /// <summary>Computes the tangent of Operand1 (in radians) and stores it in <see cref="Result"/>.</summary>
    /// <remarks>
    /// The angle must be expressed in radians. The result is undefined (±∞) when Operand1 is an odd multiple of π/2.
    /// Use <see cref="DegreesToRadians"/> to convert first if needed.
    /// </remarks>
    public void Tan()
    {
        Result = System.Math.Tan(Operand1);
    }

    /// <summary>Computes the arcsine (in radians) of Operand1 and stores it in <see cref="Result"/>.</summary>
    /// <remarks>The result is in the range [−π/2, π/2].</remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <see cref="Operand1"/> is <see cref="double.NaN"/> or outside the range [−1, 1].
    /// </exception>
    public void Asin()
    {
        if (double.IsNaN(Operand1) || Operand1 < -1 || Operand1 > 1)
            throw new ArgumentOutOfRangeException(nameof(Operand1), "Value must be in the range [-1, 1].");
        Result = System.Math.Asin(Operand1);
    }

    /// <summary>Computes the arccosine (in radians) of Operand1 and stores it in <see cref="Result"/>.</summary>
    /// <remarks>The result is in the range [0, π].</remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <see cref="Operand1"/> is outside the range [−1, 1].
    /// </exception>
    public void Acos()
    {
        if (Operand1 < -1 || Operand1 > 1)
            throw new ArgumentOutOfRangeException(nameof(Operand1), "Value must be in the range [-1, 1].");
        Result = System.Math.Acos(Operand1);
    }

    /// <summary>Computes the arctangent (in radians) of Operand1 and stores it in <see cref="Result"/>.</summary>
    /// <remarks>The result is in the range [−π/2, π/2].</remarks>
    public void Atan()
    {
        Result = System.Math.Atan(Operand1);
    }

    /// <summary>
    /// Computes the arctangent of Operand1/Operand2 (in radians), using the signs of both operands
    /// to determine the correct quadrant, and stores it in <see cref="Result"/>.
    /// </summary>
    /// <remarks>The result is in the range [−π, π]. Operand1 is the y-component and Operand2 is the x-component.</remarks>
    public void Atan2()
    {
        Result = System.Math.Atan2(Operand1, Operand2);
    }

    // ── Hyperbolic methods ─────────────────────────────────────────────────

    /// <summary>Computes the hyperbolic sine of Operand1 and stores it in <see cref="Result"/>.</summary>
    /// <remarks>Equivalent to (e^x − e^(−x)) / 2.</remarks>
    public void Sinh()
    {
        Result = System.Math.Sinh(Operand1);
    }

    /// <summary>Computes the hyperbolic cosine of Operand1 and stores it in <see cref="Result"/>.</summary>
    /// <remarks>Equivalent to (e^x + e^(−x)) / 2. The result is always ≥ 1.</remarks>
    public void Cosh()
    {
        Result = System.Math.Cosh(Operand1);
    }

    /// <summary>Computes the hyperbolic tangent of Operand1 and stores it in <see cref="Result"/>.</summary>
    /// <remarks>Equivalent to Sinh(x) / Cosh(x). The result is always in the range (−1, 1).</remarks>
    public void Tanh()
    {
        Result = System.Math.Tanh(Operand1);
    }

    // ── Logarithmic / Exponential methods ─────────────────────────────────

    /// <summary>Computes the natural logarithm (base e) of Operand1 and stores it in <see cref="Result"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <see cref="Operand1"/> is zero or negative.
    /// </exception>
    public void Log()
    {
        if (Operand1 <= 0)
            throw new ArgumentOutOfRangeException(nameof(Operand1), "Value must be positive.");
        Result = System.Math.Log(Operand1);
    }

    /// <summary>Computes the base-10 logarithm of Operand1 and stores it in <see cref="Result"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <see cref="Operand1"/> is zero or negative.
    /// </exception>
    public void Log10()
    {
        if (Operand1 <= 0)
            throw new ArgumentOutOfRangeException(nameof(Operand1), "Value must be positive.");
        Result = System.Math.Log10(Operand1);
    }

    /// <summary>Computes the base-2 logarithm of Operand1 and stores it in <see cref="Result"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <see cref="Operand1"/> is zero or negative.
    /// </exception>
    public void Log2()
    {
        if (Operand1 <= 0)
            throw new ArgumentOutOfRangeException(nameof(Operand1), "Value must be positive.");
        Result = System.Math.Log2(Operand1);
    }

    /// <summary>Computes e raised to the power of Operand1 and stores it in <see cref="Result"/>.</summary>
    /// <remarks>This is the inverse of <see cref="Log"/>.</remarks>
    public void Exp()
    {
        Result = System.Math.Exp(Operand1);
    }

    /// <summary>Computes Operand1 raised to the power of Operand2 and stores it in <see cref="Result"/>.</summary>
    /// <remarks>Equivalent to Operand1^Operand2. Supports fractional and negative exponents.</remarks>
    public void Power()
    {
        Result = System.Math.Pow(Operand1, Operand2);
    }

    /// <summary>Computes the square root of Operand1 and stores it in <see cref="Result"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <see cref="Operand1"/> is negative.
    /// </exception>
    public void Sqrt()
    {
        if (Operand1 < 0)
            throw new ArgumentOutOfRangeException(nameof(Operand1), "Value must be non-negative.");
        Result = System.Math.Sqrt(Operand1);
    }

    /// <summary>Computes the cube root of Operand1 and stores it in <see cref="Result"/>.</summary>
    /// <remarks>Unlike <see cref="Sqrt"/>, this method accepts negative values and returns a negative result.</remarks>
    public void Cbrt()
    {
        Result = System.Math.Cbrt(Operand1);
    }

    // ── Rounding / Absolute value methods ─────────────────────────────────

    /// <summary>Returns the absolute value of Operand1 and stores it in <see cref="Result"/>.</summary>
    /// <remarks>For negative values the sign is removed; positive values and zero are unchanged.</remarks>
    public void Abs()
    {
        Result = System.Math.Abs(Operand1);
    }

    /// <summary>Returns the largest integer less than or equal to Operand1 and stores it in <see cref="Result"/>.</summary>
    /// <remarks>Also known as the floor function. For example, Floor(2.9) = 2 and Floor(-2.1) = -3.</remarks>
    public void Floor()
    {
        Result = System.Math.Floor(Operand1);
    }

    /// <summary>Returns the smallest integer greater than or equal to Operand1 and stores it in <see cref="Result"/>.</summary>
    /// <remarks>Also known as the ceiling function. For example, Ceiling(2.1) = 3 and Ceiling(-2.9) = -2.</remarks>
    public void Ceiling()
    {
        Result = System.Math.Ceiling(Operand1);
    }

    /// <summary>Rounds Operand1 to the nearest integer and stores it in <see cref="Result"/>.</summary>
    /// <remarks>Midpoint values (e.g. 0.5) are rounded to the nearest even integer (banker's rounding).</remarks>
    public void Round()
    {
        Result = System.Math.Round(Operand1);
    }

    /// <summary>Returns the integer part of Operand1, truncating toward zero, and stores it in <see cref="Result"/>.</summary>
    /// <remarks>For example, Truncate(2.9) = 2 and Truncate(-2.9) = -2.</remarks>
    public void Truncate()
    {
        Result = System.Math.Truncate(Operand1);
    }

    // ── Additional scientific methods ──────────────────────────────────────

    /// <summary>
    /// Computes the length of the hypotenuse of a right-angled triangle with legs Operand1 and Operand2
    /// and stores it in <see cref="Result"/>.
    /// </summary>
    /// <remarks>
    /// Equivalent to sqrt(Operand1² + Operand2²) but uses a numerically stable algorithm
    /// that avoids overflow and underflow for large or small operand values.
    /// </remarks>
    public void Hypot()
    {
        Result = double.Hypot(Operand1, Operand2);
    }

    /// <summary>Computes the remainder of Operand1 divided by Operand2 (using the C# % operator) and stores it in <see cref="Result"/>.</summary>
    /// <remarks>
    /// The result has the same sign as Operand1. This is the truncated-division remainder,
    /// not the IEEE 754 remainder (see <see cref="System.Math.IEEERemainder"/>).
    /// </remarks>
    /// <exception cref="DivideByZeroException">Thrown when <see cref="Operand2"/> is zero.</exception>
    public void Mod()
    {
        if (Operand2 == 0)
            throw new DivideByZeroException("Cannot compute modulo with a zero divisor.");
        Result = Operand1 % Operand2;
    }

    /// <summary>Converts Operand1 from degrees to radians and stores it in <see cref="Result"/>.</summary>
    /// <remarks>Equivalent to Operand1 × π / 180.</remarks>
    public void DegreesToRadians()
    {
        Result = Operand1 * System.Math.PI / 180.0;
    }

    /// <summary>Converts Operand1 from radians to degrees and stores it in <see cref="Result"/>.</summary>
    /// <remarks>Equivalent to Operand1 × 180 / π.</remarks>
    public void RadiansToDegrees()
    {
        Result = Operand1 * 180.0 / System.Math.PI;
    }

    /// <summary>
    /// Computes the factorial of Operand1 (treated as a non-negative integer) and stores it in <see cref="Result"/>.
    /// </summary>
    /// <remarks>
    /// The fractional part of Operand1 is truncated before the calculation. For example, Factorial(5.7) = 5! = 120.
    /// Note that the result grows very rapidly; values above ~170 exceed <see cref="double.MaxValue"/>.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the truncated integer value of <see cref="Operand1"/> is negative.
    /// </exception>
    public void Factorial()
    {
        int n = (int)Operand1;
        if (n < 0)
            throw new ArgumentOutOfRangeException(nameof(Operand1), "Value must be a non-negative integer.");
        double factorial = 1;
        for (int i = 2; i <= n; i++)
            factorial *= i;
        Result = factorial;
    }

    /// <summary>Returns the sign of Operand1 and stores it in <see cref="Result"/>.</summary>
    /// <remarks>Returns −1 if Operand1 is negative, 0 if it is zero, or 1 if it is positive.</remarks>
    public void Sign()
    {
        Result = System.Math.Sign(Operand1);
    }

    /// <summary>Returns the larger of Operand1 and Operand2 and stores it in <see cref="Result"/>.</summary>
    public void Max()
    {
        Result = System.Math.Max(Operand1, Operand2);
    }

    /// <summary>Returns the smaller of Operand1 and Operand2 and stores it in <see cref="Result"/>.</summary>
    public void Min()
    {
        Result = System.Math.Min(Operand1, Operand2);
    }

}