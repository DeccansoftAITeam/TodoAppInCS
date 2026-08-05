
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

    /// <summary>Computes the sine of Operand1 (in radians).</summary>
    public void Sin()
    {
        Result = System.Math.Sin(Operand1);
    }

    /// <summary>Computes the cosine of Operand1 (in radians).</summary>
    public void Cos()
    {
        Result = System.Math.Cos(Operand1);
    }

    /// <summary>Computes the tangent of Operand1 (in radians).</summary>
    public void Tan()
    {
        Result = System.Math.Tan(Operand1);
    }

    /// <summary>Computes the arcsine (in radians) of Operand1. Operand1 must be in [-1, 1].</summary>
public void Asin()
{
    if (double.IsNaN(Operand1) || Operand1 < -1 || Operand1 > 1)
        throw new ArgumentOutOfRangeException(nameof(Operand1), "Value must be in the range [-1, 1].");
    Result = System.Math.Asin(Operand1);
}

    /// <summary>Computes the arccosine (in radians) of Operand1. Operand1 must be in [-1, 1].</summary>
    public void Acos()
    {
        if (Operand1 < -1 || Operand1 > 1)
            throw new ArgumentOutOfRangeException(nameof(Operand1), "Value must be in the range [-1, 1].");
        Result = System.Math.Acos(Operand1);
    }

    /// <summary>Computes the arctangent (in radians) of Operand1.</summary>
    public void Atan()
    {
        Result = System.Math.Atan(Operand1);
    }

    /// <summary>Computes the arctangent of Operand1/Operand2, using signs to determine the quadrant.</summary>
    public void Atan2()
    {
        Result = System.Math.Atan2(Operand1, Operand2);
    }

    // ── Hyperbolic methods ─────────────────────────────────────────────────

    /// <summary>Computes the hyperbolic sine of Operand1.</summary>
    public void Sinh()
    {
        Result = System.Math.Sinh(Operand1);
    }

    /// <summary>Computes the hyperbolic cosine of Operand1.</summary>
    public void Cosh()
    {
        Result = System.Math.Cosh(Operand1);
    }

    /// <summary>Computes the hyperbolic tangent of Operand1.</summary>
    public void Tanh()
    {
        Result = System.Math.Tanh(Operand1);
    }

    // ── Logarithmic / Exponential methods ─────────────────────────────────

    /// <summary>Computes the natural logarithm (base e) of Operand1. Operand1 must be positive.</summary>
    public void Log()
    {
        if (Operand1 <= 0)
            throw new ArgumentOutOfRangeException(nameof(Operand1), "Value must be positive.");
        Result = System.Math.Log(Operand1);
    }

    /// <summary>Computes the base-10 logarithm of Operand1. Operand1 must be positive.</summary>
    public void Log10()
    {
        if (Operand1 <= 0)
            throw new ArgumentOutOfRangeException(nameof(Operand1), "Value must be positive.");
        Result = System.Math.Log10(Operand1);
    }

    /// <summary>Computes the base-2 logarithm of Operand1. Operand1 must be positive.</summary>
    public void Log2()
    {
        if (Operand1 <= 0)
            throw new ArgumentOutOfRangeException(nameof(Operand1), "Value must be positive.");
        Result = System.Math.Log2(Operand1);
    }

    /// <summary>Computes e raised to the power of Operand1.</summary>
    public void Exp()
    {
        Result = System.Math.Exp(Operand1);
    }

    /// <summary>Computes Operand1 raised to the power of Operand2.</summary>
    public void Power()
    {
        Result = System.Math.Pow(Operand1, Operand2);
    }

    /// <summary>Computes the square root of Operand1. Operand1 must be non-negative.</summary>
    public void Sqrt()
    {
        if (Operand1 < 0)
            throw new ArgumentOutOfRangeException(nameof(Operand1), "Value must be non-negative.");
        Result = System.Math.Sqrt(Operand1);
    }

    /// <summary>Computes the cube root of Operand1.</summary>
    public void Cbrt()
    {
        Result = System.Math.Cbrt(Operand1);
    }

    // ── Rounding / Absolute value methods ─────────────────────────────────

    /// <summary>Returns the absolute value of Operand1.</summary>
    public void Abs()
    {
        Result = System.Math.Abs(Operand1);
    }

    /// <summary>Returns the largest integer less than or equal to Operand1.</summary>
    public void Floor()
    {
        Result = System.Math.Floor(Operand1);
    }

    /// <summary>Returns the smallest integer greater than or equal to Operand1.</summary>
    public void Ceiling()
    {
        Result = System.Math.Ceiling(Operand1);
    }

    /// <summary>Rounds Operand1 to the nearest integer (midpoint rounds to even).</summary>
    public void Round()
    {
        Result = System.Math.Round(Operand1);
    }

    /// <summary>Returns the integer part of Operand1 (truncates toward zero).</summary>
    public void Truncate()
    {
        Result = System.Math.Truncate(Operand1);
    }

    // ── Additional scientific methods ──────────────────────────────────────

    /// <summary>Computes the hypotenuse: sqrt(Operand1² + Operand2²).</summary>
    public void Hypot()
    {
        Result = System.Math.Sqrt(Operand1 * Operand1 + Operand2 * Operand2);
    }

/// <summary>Computes Operand1 modulo Operand2 (remainder operator %). Operand2 must not be zero.</summary>
    public void Mod()
    {
        if (Operand2 == 0)
            throw new DivideByZeroException("Cannot compute modulo with a zero divisor.");
        Result = Operand1 % Operand2;
    }

    /// <summary>Converts Operand1 from degrees to radians.</summary>
    public void DegreesToRadians()
    {
        Result = Operand1 * System.Math.PI / 180.0;
    }

    /// <summary>Converts Operand1 from radians to degrees.</summary>
    public void RadiansToDegrees()
    {
        Result = Operand1 * 180.0 / System.Math.PI;
    }

    /// <summary>Computes the factorial of Operand1 (treated as a non-negative integer).</summary>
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

    /// <summary>Returns the sign of Operand1: -1, 0, or 1.</summary>
    public void Sign()
    {
        Result = System.Math.Sign(Operand1);
    }

    /// <summary>Returns the larger of Operand1 and Operand2.</summary>
    public void Max()
    {
        Result = System.Math.Max(Operand1, Operand2);
    }

    /// <summary>Returns the smaller of Operand1 and Operand2.</summary>
    public void Min()
    {
        Result = System.Math.Min(Operand1, Operand2);
    }

}