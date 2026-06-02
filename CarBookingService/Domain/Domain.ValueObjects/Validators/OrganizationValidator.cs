using Domain.ValueObjects.Base;
using Domain.ValueObjects.Exceptions;

namespace Domain.ValueObjects.Validators;

public class OrganizationValidator : IValidator<string>
{
    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentNullOrWhiteSpaceException("Организация");

        if (value.Length < 2)
            throw new ArgumentShortValueException("Организация", 2);

        if (value.Length > 100)
            throw new ArgumentLongValueException("Организация", 100);
    }
}
