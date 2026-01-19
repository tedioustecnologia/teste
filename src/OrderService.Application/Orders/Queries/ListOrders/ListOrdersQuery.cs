using MediatR;

using OrderService.Application.Common.Models;

namespace OrderService.Application.Orders.Queries.ListOrders;

public record ListOrdersQuery(int Page = 1, int PageSize = 20, string? Status = null) : IRequest<Result<List<OrderReadModel>>>;
