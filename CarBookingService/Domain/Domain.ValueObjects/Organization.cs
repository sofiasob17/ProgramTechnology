using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class Organization : ValueObject<string>
{
    private Organization()
    {
    }

    public Organization(string value)
        : base(
            new OrganizationValidator(),
            value)
    {
    }
}