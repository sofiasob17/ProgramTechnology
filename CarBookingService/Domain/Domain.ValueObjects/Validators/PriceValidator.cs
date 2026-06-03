using Domain.ValueObjects.Base;
using Domain.ValueObjects.Exceptions;

namespace Domain.ValueObjects.Validators;

public class PriceValidator : IValidator<decimal>
{
    public void Validate(decimal value)
    {
        if (value <= 0)
            throw new PriceNonPositiveException(
                "Стоимость аренды должна быть больше нуля.",
                nameof(value),
                value);

        if (!HasValidPrecision(value))
            throw new PriceHasMoreThanTwoDecimalPlacesException(
                "Стоимость аренды может содержать не более двух знаков после запятой.",
                nameof(value),
                value);
    }

    private bool HasValidPrecision(decimal value)
    {
        value *= 100;
        value -= (int)value;

        return value == 0m;
    }
}