using MediatR;

using OrderService.Application.Common.Models;

namespace OrderService.Application.Orders.Commands.DeleteOrder;

public record DeleteOrderCommand(Guid Id) : IRequest<Result>;
