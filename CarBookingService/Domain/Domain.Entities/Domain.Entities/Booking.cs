using Domain.Entities.Base;
using Domain.Entities.Enums;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Booking : Entity
{
    public Guid ClientId { get; private set; }

    public Guid CarId { get; private set; }

    public DateTime StartTime { get; private set; }

    public DateTime EndTime { get; private set; }

    public RentalPeriod RentalPeriod { get; private set; }

    public bool IsExtended { get; private set; }

    public BookingStatus Status { get; private set; }

    private Booking()
    {
    }

    public Booking(
        Guid id,
        Guid clientId,
        Guid carId,
        DateTime startTime,
        DateTime endTime,
        RentalPeriod rentalPeriod)
        : base(id)
    {
        ClientId = clientId;
        CarId = carId;

        StartTime = startTime;
        EndTime = endTime;

        RentalPeriod = rentalPeriod;

        IsExtended = false;

        Status = BookingStatus.Active;
    }

    public void Extend(RentalPeriod newPeriod)
    {
        RentalPeriod = newPeriod;
        IsExtended = true;
    }

    public void Finish()
    {
        Status = BookingStatus.Finished;
    }
}