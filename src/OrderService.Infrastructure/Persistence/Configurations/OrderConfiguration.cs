using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using OrderService.Domain.Entities;

namespace OrderService.Infrastructure.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.Id);

        builder.Property(o => o.TotalAmount)
            .HasPrecision(18, 2);

        builder.OwnsMany(o => o.Items, item =>
        {
            item.HasKey(i => i.Id);
            item.WithOwner().HasForeignKey("OrderId");

            item.Property(i => i.UnitPrice).HasPrecision(18, 2);
            item.Property(i => i.TotalPrice).HasPrecision(18, 2);
        });

        builder.HasOne<Customer>()
            .WithMany()
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
