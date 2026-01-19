using MediatR;

using OrderService.Application.Common.Models;

namespace OrderService.Application.Orders.Commands.CreateOrder;

public record CreateOrderCommand(List<CreateOrderItemDto> Items) : IRequest<Result<Guid>>;

public record CreateOrderItemDto(Guid ProductId, int Quantity);
