using MediatR;

using OrderService.Application.Common.Models;

namespace OrderService.Application.Orders.Queries.GetOrderDetails;

public record GetOrderDetailsQuery(Guid Id) : IRequest<Result<OrderReadModel>>;
