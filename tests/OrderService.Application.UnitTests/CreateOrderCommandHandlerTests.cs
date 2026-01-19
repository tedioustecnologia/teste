using FluentAssertions;

using Moq;

using OrderService.Application.Common.Interfaces;
using OrderService.Application.Orders.Commands.CreateOrder;
using OrderService.Domain.Entities;

namespace OrderService.Application.UnitTests;

public class CreateOrderCommandHandlerTests
{
    private readonly Mock<IOrderWriteRepository> _orderRepositoryMock;
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly Mock<IMessagePublisher> _messagePublisherMock;
    private readonly CreateOrderCommandHandler _handler;

    public CreateOrderCommandHandlerTests()
    {
        _orderRepositoryMock = new Mock<IOrderWriteRepository>();
        _productRepositoryMock = new Mock<IProductRepository>();
        _messagePublisherMock = new Mock<IMessagePublisher>();
        _handler = new CreateOrderCommandHandler(
            _orderRepositoryMock.Object,
            _productRepositoryMock.Object,
            _messagePublisherMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_ShouldCreateOrderAndPublishEvent()
    {
        
        var productId = Guid.NewGuid();
        var command = new CreateOrderCommand(new List<CreateOrderItemDto>
        {
            new CreateOrderItemDto(productId, 2)
        });

        var product = new Product(productId, "Test Product", 100m);
        _productRepositoryMock.Setup(x => x.GetByIdsAsync(It.IsAny<List<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Product> { product });

        
        var result = await _handler.Handle(command, CancellationToken.None);

        
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();

        _orderRepositoryMock.Verify(x => x.AddAsync(It.Is<Order>(o => o.Items.Count == 1), It.IsAny<CancellationToken>()), Times.Once);
        _messagePublisherMock.Verify(x => x.PublishAsync("order-events", "order.created", It.IsAny<object>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ProductNotFound_ShouldReturnFailure()
    {
        
        var productId = Guid.NewGuid();
        var command = new CreateOrderCommand(new List<CreateOrderItemDto>
        {
            new CreateOrderItemDto(productId, 2)
        });

        _productRepositoryMock.Setup(x => x.GetByIdsAsync(It.IsAny<List<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Product>());

        
        var result = await _handler.Handle(command, CancellationToken.None);

        
        result.IsSuccess.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Message.Contains("One or more products not found"));
        _orderRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
