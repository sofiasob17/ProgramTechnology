using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class Organization(string value)
    : ValueObject<string>(
        new OrganizationValidator(),
        value);