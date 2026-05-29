using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;

public class ProductionYear(int value)
    : ValueObject<int>(
        new ProductionYearValidator(),
        value);