using FluentAssertions;

using OrderService.Domain.Entities;

namespace OrderService.Domain.UnitTests;

public class OrderItemTests
{
    [Fact]
    public void Constructor_ShouldCalculateTotalPrice()
    {
        
        var productId = Guid.NewGuid();
        var productName = "Test Product";
        var unitPrice = 15.0m;
        var quantity = 3;

        
        var item = new OrderItem(productId, productName, unitPrice, quantity);

        
        item.Id.Should().NotBeEmpty();
        item.ProductId.Should().Be(productId);
        item.ProductName.Should().Be(productName);
        item.UnitPrice.Should().Be(unitPrice);
        item.Quantity.Should().Be(quantity);
        item.TotalPrice.Should().Be(45.0m);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_InvalidQuantity_ShouldThrowArgumentException(int quantity)
    {
        
        var productId = Guid.NewGuid();
        var productName = "Test Product";
        var unitPrice = 15.0m;

        
        var act = () => new OrderItem(productId, productName, unitPrice, quantity);

        
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Quantity must be greater than zero.*");
    }
}
