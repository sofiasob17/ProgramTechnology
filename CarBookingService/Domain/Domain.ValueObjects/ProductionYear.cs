using Domain.ValueObjects.Base;
using Domain.ValueObjects.Validators;

namespace Domain.ValueObjects;
public class ProductionYear : ValueObject<int>
{
    private ProductionYear()
    {
    }

    public ProductionYear(int value)
        : base(
            new ProductionYearValidator(),
            value)
    {
    }
}