using MediatR;

using OrderService.Application.Common.Interfaces;
using OrderService.Application.Common.Models;

namespace OrderService.Application.Orders.Queries.GetOrderDetails;

public class GetOrderDetailsQueryHandler : IRequestHandler<GetOrderDetailsQuery, Result<OrderReadModel>>
{
    private readonly IOrderReadRepository _readRepository;

    public GetOrderDetailsQueryHandler(IOrderReadRepository readRepository)
    {
        _readRepository = readRepository;
    }

    public async Task<Result<OrderReadModel>> Handle(GetOrderDetailsQuery request, CancellationToken cancellationToken)
    {
        var order = await _readRepository.GetByIdAsync(request.Id, cancellationToken);
        if (order == null)
        {
            return Result<OrderReadModel>.Failure(new Error("NotFound", $"Order with ID {request.Id} not found."));
        }

        return Result<OrderReadModel>.Success(order);
    }
}
