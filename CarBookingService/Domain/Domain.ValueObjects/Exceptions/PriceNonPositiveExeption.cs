namespace Domain.ValueObjects.Exceptions;

/// <summary>
/// Thrown when price is less than or equal to zero.
/// </summary>
public class PriceNonPositiveException(
    string message,
    string paramName,
    decimal value)
    : ArgumentException(message, paramName)
{
    public decimal Value => value;
}