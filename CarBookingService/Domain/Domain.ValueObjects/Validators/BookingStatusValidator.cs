using Domain.ValueObjects.Base;
using Domain.ValueObjects.Exceptions;

namespace Domain.ValueObjects.Validators;

public class BookingStatusValidator : IValidator<string>
{
    public void Validate(string value)
    {
        var r = Status.
        string[] statuses =
        [
            "ACTIVE",
            "FINISHED"
        ];

        if (!statuses.Contains(value))
            throw new ArgumentInvalidValueException("Статус бронирования");
    }

    public enum Status
    { 
    Active,

    }
}
