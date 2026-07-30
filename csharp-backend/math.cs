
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

}