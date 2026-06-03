namespace Domain.ValueObjects.Exceptions;

/// <summary>
/// Thrown when price has more than two decimal places.
/// </summary>
public class PriceHasMoreThanTwoDecimalPlacesException(
    string message,
    string paramName,
    decimal value)
    : ArgumentException(message, paramName)
{
    public decimal Value => value;
}