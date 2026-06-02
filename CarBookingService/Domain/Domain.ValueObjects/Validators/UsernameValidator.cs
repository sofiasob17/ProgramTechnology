using Domain.ValueObjects.Base;
using Domain.ValueObjects.Exceptions;

namespace Domain.ValueObjects.Validators;

public class UsernameValidator : IValidator<string>
{
    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentNullOrWhiteSpaceException("Пользователь");

        if (value.Length < 2)
            throw new ArgumentShortValueException("Пользователь", 2);

        if (value.Length > 50)
            throw new ArgumentLongValueException("Пользователь", 50);
    }
}