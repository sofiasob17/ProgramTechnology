using Domain.ValueObjects.Base;
using Domain.ValueObjects.Exceptions;

namespace Domain.ValueObjects.Validators;

public class UsernameValidator : IValidator<string>
{
    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentNullOrWhiteSpaceException(nameof(value));

        if (value.Length < 3)
            throw new ArgumentShortValueException(nameof(value), 3);

        if (value.Length > 50)
            throw new ArgumentLongValueException(nameof(value), 50);
    }
}