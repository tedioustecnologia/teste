using OrderService.Application.Common.Models;

namespace OrderService.Application.Common.Interfaces;

public interface IOrderProjectionService
{
    Task<OrderReadModel?> GetOrderForProjectionAsync(Guid orderId, CancellationToken cancellationToken);
}
