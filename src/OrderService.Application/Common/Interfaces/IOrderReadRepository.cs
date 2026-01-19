using OrderService.Application.Common.Models;

namespace OrderService.Application.Common.Interfaces;

public interface IOrderReadRepository
{
    Task<List<OrderReadModel>> GetAllAsync(int page, int pageSize, string? status, CancellationToken cancellationToken);

    Task<OrderReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    
    Task UpsertAsync(OrderReadModel order, CancellationToken cancellationToken);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
