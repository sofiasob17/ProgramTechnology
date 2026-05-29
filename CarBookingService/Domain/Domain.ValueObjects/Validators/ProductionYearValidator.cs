using Domain.ValueObjects.Base;
using Domain.ValueObjects.Exceptions;

namespace Domain.ValueObjects.Validators;

public class ProductionYearValidator : IValidator<int>
{
    public void Validate(int value)
    {
        if (value < 1950)
            throw new ArgumentInvalidValueException(nameof(value));

        if (value > DateTime.UtcNow.Year + 1)
            throw new ArgumentInvalidValueException(nameof(value));
    }
}
