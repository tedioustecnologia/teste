using MediatR;

using OrderService.Application.Common.Interfaces;
using OrderService.Application.Common.Models;

namespace OrderService.Application.Orders.Queries.ListOrders;

public class ListOrdersQueryHandler : IRequestHandler<ListOrdersQuery, Result<List<OrderReadModel>>>
{
    private readonly IOrderReadRepository _readRepository;

    public ListOrdersQueryHandler(IOrderReadRepository readRepository)
    {
        _readRepository = readRepository;
    }

    public async Task<Result<List<OrderReadModel>>> Handle(ListOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _readRepository.GetAllAsync(request.Page, request.PageSize, request.Status, cancellationToken);
        return Result<List<OrderReadModel>>.Success(orders);
    }
}
