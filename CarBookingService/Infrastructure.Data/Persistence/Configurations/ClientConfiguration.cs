using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Persistence.Configurations;

public class ClientConfiguration
    : IEntityTypeConfiguration<Client>
{
    public void Configure(
        EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("clients");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id);

        builder.OwnsOne(
            x => x.Username,
            username =>
            {
                username.Property(x => x.Value)
                    .HasColumnName("username")
                    .HasMaxLength(50)
                    .IsRequired();
            });
    }
}