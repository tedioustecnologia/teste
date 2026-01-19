using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using OrderService.Domain.Entities;

namespace OrderService.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Price)
            .HasPrecision(18, 2);

        builder.HasData(
            new Product(Guid.Parse("10000000-0000-0000-0000-000000000001"), "Playstation 5", 4000.00m),
            new Product(Guid.Parse("20000000-0000-0000-0000-000000000002"), "Steam Deck OLED", 3500.00m),
            new Product(Guid.Parse("30000000-0000-0000-0000-000000000003"), "Placa de Video 5070 TI", 5000.00m)
        );
    }
}
