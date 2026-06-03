using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Persistence.Configurations;

public class BookingConfiguration
    : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("bookings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .IsRequired();

        builder.Property(x => x.ClientId)
            .HasColumnName("client_id")
            .IsRequired();

        builder.Property(x => x.CarId)
            .HasColumnName("car_id")
            .IsRequired();

        builder.Property(x => x.StartTime)
            .HasColumnName("start_time")
            .IsRequired();

        builder.Property(x => x.EndTime)
            .HasColumnName("end_time")
            .IsRequired();

        builder.OwnsOne(
            x => x.RentalPeriod,
            period =>
            {
                period.Property(x => x.Value)
                    .HasColumnName("rental_period")
                    .IsRequired();
            });

        builder.Property(x => x.IsExtended)
            .HasColumnName("is_extended")
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasOne<Client>()
            .WithMany()
            .HasForeignKey(x => x.ClientId);

        builder.HasOne<Car>()
            .WithMany()
            .HasForeignKey(x => x.CarId);
    }
}