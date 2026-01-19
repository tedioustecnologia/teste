using FluentAssertions;

using OrderService.Domain.Entities;

namespace OrderService.Domain.UnitTests;

public class OrderTests
{
    [Fact]
    public void Constructor_ShouldInitializeWithDefaultValues()
    {
        
        var customerId = Guid.NewGuid();

        
        var order = new Order(customerId);

        
        order.Id.Should().NotBeEmpty();
        order.CustomerId.Should().Be(customerId);
        order.OrderDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        order.Status.Should().Be(Enums.OrderStatus.Created);
        order.Items.Should().BeEmpty();
        order.TotalAmount.Should().Be(0);
    }

    [Fact]
    public void AddItem_ShouldAddOrderItemAndRecalculateTotal()
    {
        
        var order = new Order(Guid.NewGuid());
        var productId = Guid.NewGuid();
        var productName = "Test Product";
        var unitPrice = 10.5m;
        var quantity = 2;

        
        order.AddItem(productId, productName, unitPrice, quantity);

        
        order.Items.Should().HaveCount(1);
        var item = order.Items.First();
        item.ProductId.Should().Be(productId);
        item.ProductName.Should().Be(productName);
        item.UnitPrice.Should().Be(unitPrice);
        item.Quantity.Should().Be(quantity);
        item.TotalPrice.Should().Be(21.0m);
        order.TotalAmount.Should().Be(21.0m);
    }

    [Fact]
    public void AddItem_MultipleItems_ShouldSumTotals()
    {
        
        var order = new Order(Guid.NewGuid());

        
        order.AddItem(Guid.NewGuid(), "Product 1", 10m, 1);
        order.AddItem(Guid.NewGuid(), "Product 2", 20m, 2);

        
        order.TotalAmount.Should().Be(50m);
    }

    [Fact]
    public void ReplaceItems_ShouldOverrideExistingItems()
    {
        
        var order = new Order(Guid.NewGuid());
        order.AddItem(Guid.NewGuid(), "Old Item", 100m, 1);

        var newItems = new List<OrderItem>
        {
            new OrderItem(Guid.NewGuid(), "New Item 1", 50m, 1),
            new OrderItem(Guid.NewGuid(), "New Item 2", 30m, 2)
        };

        
        order.ReplaceItems(newItems);

        
        order.Items.Should().HaveCount(2);
        order.TotalAmount.Should().Be(110m);
    }

    [Fact]
    public void ReplaceItems_EmptyList_ShouldThrowArgumentException()
    {
        
        var order = new Order(Guid.NewGuid());
        var emptyItems = new List<OrderItem>();

        
        var act = () => order.ReplaceItems(emptyItems);

        
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Order must have at least one item.*");
    }

    [Fact]
    public void UpdateStatus_ShouldChangeStatus()
    {
        
        var order = new Order(Guid.NewGuid());

        
        order.UpdateStatus(Enums.OrderStatus.Paid);

        
        order.Status.Should().Be(Enums.OrderStatus.Paid);
    }
}
