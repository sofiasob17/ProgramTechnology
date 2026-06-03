using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Persistence.Configurations;

public class ManagerConfiguration
    : IEntityTypeConfiguration<Manager>
{
    public void Configure(EntityTypeBuilder<Manager> builder)
    {
        builder.ToTable("managers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .IsRequired();

        builder.OwnsOne(
            x => x.Username,
            username =>
            {
                username.Property(x => x.Value)
                    .HasColumnName("username")
                    .HasMaxLength(50)
                    .IsRequired();
            });

        builder.OwnsOne(
            x => x.Organization,
            organization =>
            {
                organization.Property(x => x.Value)
                    .HasColumnName("organization")
                    .HasMaxLength(100)
                    .IsRequired();
            });
    }
}