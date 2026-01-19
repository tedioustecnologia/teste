using FluentAssertions;

using Moq;

using OrderService.Application.Common.Interfaces;
using OrderService.Application.Orders.Commands.DeleteOrder;
using OrderService.Domain.Entities;

namespace OrderService.Application.UnitTests;

public class DeleteOrderCommandHandlerTests
{
    private readonly Mock<IOrderWriteRepository> _orderRepositoryMock;
    private readonly Mock<IMessagePublisher> _messagePublisherMock;
    private readonly DeleteOrderCommandHandler _handler;

    public DeleteOrderCommandHandlerTests()
    {
        _orderRepositoryMock = new Mock<IOrderWriteRepository>();
        _messagePublisherMock = new Mock<IMessagePublisher>();
        _handler = new DeleteOrderCommandHandler(_orderRepositoryMock.Object, _messagePublisherMock.Object);
    }

    [Fact]
    public async Task Handle_ExistingOrder_ShouldDeleteAndPublishEvent()
    {
        
        var orderId = Guid.NewGuid();
        var order = new Order(Guid.NewGuid());
        _orderRepositoryMock.Setup(x => x.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var command = new DeleteOrderCommand(orderId);

        
        var result = await _handler.Handle(command, CancellationToken.None);

        
        result.IsSuccess.Should().BeTrue();
        _orderRepositoryMock.Verify(x => x.DeleteAsync(order, It.IsAny<CancellationToken>()), Times.Once);
        _messagePublisherMock.Verify(x => x.PublishAsync("order-events", "order.deleted", It.IsAny<object>()), Times.Once);
    }

    [Fact]
    public async Task Handle_NonExistingOrder_ShouldReturnFailure()
    {
        
        var orderId = Guid.NewGuid();
        _orderRepositoryMock.Setup(x => x.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        var command = new DeleteOrderCommand(orderId);

        
        var result = await _handler.Handle(command, CancellationToken.None);

        
        result.IsSuccess.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Code == "NotFound");
    }
}
