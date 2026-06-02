using Domain.ValueObjects.Base;
using Domain.ValueObjects.Exceptions;

namespace Domain.ValueObjects.Validators;

public class CarStatusValidator : IValidator<string>
{
    public void Validate(string value)
    {
        string[] statuses =
        [
            "AVAILABLE",
            "BOOKED",
            "SERVICE"
        ];

        if (!statuses.Contains(value))
            throw new ArgumentInvalidValueException("Статус автомобиля");
    }
}
