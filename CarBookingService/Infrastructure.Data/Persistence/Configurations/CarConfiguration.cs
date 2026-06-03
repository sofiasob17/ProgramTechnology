using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Persistence.Configurations;

public class CarConfiguration
    : IEntityTypeConfiguration<Car>
{
    public void Configure(EntityTypeBuilder<Car> builder)
    {
        builder.ToTable("cars");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .IsRequired();

        builder.OwnsOne(
            x => x.Brand,
            brand =>
            {
                brand.Property(x => x.Value)
                    .HasColumnName("brand")
                    .HasMaxLength(50)
                    .IsRequired();
            });

        builder.OwnsOne(
            x => x.Model,
            model =>
            {
                model.Property(x => x.Value)
                    .HasColumnName("model")
                    .HasMaxLength(50)
                    .IsRequired();
            });

        builder.OwnsOne(
            x => x.ProductionYear,
            year =>
            {
                year.Property(x => x.Value)
                    .HasColumnName("production_year")
                    .IsRequired();
            });

        builder.OwnsOne(
            x => x.Description,
            description =>
            {
                description.Property(x => x.Value)
                    .HasColumnName("description");
            });

        builder.OwnsOne(
            x => x.PricePerHour,
            price =>
            {
                price.Property(x => x.Value)
                    .HasColumnName("price_per_hour")
                    .HasPrecision(18, 2)
                    .IsRequired();
            });

        builder.OwnsOne(
            x => x.PricePerDay,
            price =>
            {
                price.Property(x => x.Value)
                    .HasColumnName("price_per_day")
                    .HasPrecision(18, 2)
                    .IsRequired();
            });

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();
    }
}