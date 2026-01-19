using FluentAssertions;

using Moq;

using OrderService.Application.Common.Interfaces;
using OrderService.Application.Orders.Commands.UpdateOrder;
using OrderService.Domain.Entities;

namespace OrderService.Application.UnitTests;

public class UpdateOrderCommandHandlerTests
{
    private readonly Mock<IOrderWriteRepository> _orderRepositoryMock;
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly Mock<IMessagePublisher> _messagePublisherMock;
    private readonly UpdateOrderCommandHandler _handler;

    public UpdateOrderCommandHandlerTests()
    {
        _orderRepositoryMock = new Mock<IOrderWriteRepository>();
        _productRepositoryMock = new Mock<IProductRepository>();
        _messagePublisherMock = new Mock<IMessagePublisher>();
        _handler = new UpdateOrderCommandHandler(
            _orderRepositoryMock.Object,
            _productRepositoryMock.Object,
            _messagePublisherMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_ShouldUpdateOrderAndPublishEvent()
    {
        
        var orderId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var existingOrder = new Order(Guid.NewGuid());
        existingOrder.AddItem(productId, "Old Product", 50m, 1);

        var command = new UpdateOrderCommand(orderId, new List<UpdateOrderItemDto>
        {
            new UpdateOrderItemDto(productId, 3)
        }, null);

        var product = new Product(productId, "New Product", 100m);

        _orderRepositoryMock.Setup(x => x.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingOrder);
        _productRepositoryMock.Setup(x => x.GetByIdsAsync(It.IsAny<List<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Product> { product });

        
        var result = await _handler.Handle(command, CancellationToken.None);

        
        result.IsSuccess.Should().BeTrue();
        _orderRepositoryMock.Verify(x => x.UpdateAsync(It.Is<Order>(o => o.Items.Count == 1), It.IsAny<CancellationToken>()), Times.Once);
        _messagePublisherMock.Verify(x => x.PublishAsync("order-events", "order.updated", It.IsAny<object>()), Times.Once);
    }

    [Fact]
    public async Task Handle_OrderNotFound_ShouldReturnFailure()
    {
        
        var command = new UpdateOrderCommand(Guid.NewGuid(), new List<UpdateOrderItemDto>(), null);
        _orderRepositoryMock.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        
        var result = await _handler.Handle(command, CancellationToken.None);

        
        result.IsSuccess.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Code == "NotFound");
    }
}
