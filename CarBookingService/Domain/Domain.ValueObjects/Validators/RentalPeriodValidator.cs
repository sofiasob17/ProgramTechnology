using Domain.ValueObjects.Base;
using Domain.ValueObjects.Exceptions;

namespace Domain.ValueObjects.Validators;

public class RentalPeriodValidator : IValidator<int>
{
    public void Validate(int value)
    {
        if (value <= 0)
            throw new ArgumentInvalidValueException("Период аренды");
    }
}
