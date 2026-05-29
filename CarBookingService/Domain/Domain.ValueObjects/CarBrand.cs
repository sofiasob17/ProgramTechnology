using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class CarBrand(string value)
    : ValueObject<string>(
        new BrandValidator(),
        value);