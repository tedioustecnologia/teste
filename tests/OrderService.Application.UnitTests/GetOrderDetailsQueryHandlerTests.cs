using FluentAssertions;

using Moq;

using OrderService.Application.Common.Interfaces;
using OrderService.Application.Common.Models;
using OrderService.Application.Orders.Queries.GetOrderDetails;

namespace OrderService.Application.UnitTests;

public class GetOrderDetailsQueryHandlerTests
{
    private readonly Mock<IOrderReadRepository> _readRepositoryMock;
    private readonly GetOrderDetailsQueryHandler _handler;

    public GetOrderDetailsQueryHandlerTests()
    {
        _readRepositoryMock = new Mock<IOrderReadRepository>();
        _handler = new GetOrderDetailsQueryHandler(_readRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ExistingOrder_ShouldReturnOrderDetails()
    {
        
        var orderId = Guid.NewGuid();
        var orderReadModel = new OrderReadModel { Id = orderId };
        _readRepositoryMock.Setup(x => x.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(orderReadModel);

        var query = new GetOrderDetailsQuery(orderId);

        
        var result = await _handler.Handle(query, CancellationToken.None);

        
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(orderReadModel);
    }

    [Fact]
    public async Task Handle_NonExistingOrder_ShouldReturnFailure()
    {
        
        var orderId = Guid.NewGuid();
        _readRepositoryMock.Setup(x => x.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((OrderReadModel?)null);

        var query = new GetOrderDetailsQuery(orderId);

        
        var result = await _handler.Handle(query, CancellationToken.None);

        
        result.IsSuccess.Should().BeFalse();
        result.Errors.Should().Contain(e => e.Code == "NotFound");
    }
}
