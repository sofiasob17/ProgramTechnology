using Domain.Entities.Base;
using Domain.Entities.Enums;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Car : Entity
{
    public CarBrand Brand { get; private set; }

    public CarModel Model { get; private set; }

    public ProductionYear ProductionYear { get; private set; }

    public CarDescription Description { get; private set; }

    public Price PricePerHour { get; private set; }

    public Price PricePerDay { get; private set; }

    public CarStatus Status { get; private set; }

    private Car()
    {
    }
    public Car(
        Guid id,
        CarBrand brand,
        CarModel model,
        ProductionYear productionYear,
        CarDescription description,
        Price pricePerHour,
        Price pricePerDay,
        CarStatus status)
        : base(id)
    {
        Brand = brand;
        Model = model;
        ProductionYear = productionYear;
        Description = description;
        PricePerHour = pricePerHour;
        PricePerDay = pricePerDay;
        Status = status;
    }

    public void ChangeStatus(CarStatus status)
    {
        Status = status;
    }
}