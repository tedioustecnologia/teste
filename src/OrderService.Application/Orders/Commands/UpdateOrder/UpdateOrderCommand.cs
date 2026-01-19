using MediatR;

using OrderService.Application.Common.Models;
using OrderService.Domain.Enums;

namespace OrderService.Application.Orders.Commands.UpdateOrder;

public record UpdateOrderCommand(Guid Id, List<UpdateOrderItemDto> Items, OrderStatus? Status = null) : IRequest<Result>;

public record UpdateOrderItemDto(Guid ProductId, int Quantity);
