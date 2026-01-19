using OrderService.Domain.Entities;

namespace OrderService.Application.Common.Interfaces;

public interface IOrderWriteRepository
{
    Task AddAsync(Order order, CancellationToken cancellationToken);

    Task UpdateAsync(Order order, CancellationToken cancellationToken);

    Task DeleteAsync(Order order, CancellationToken cancellationToken);

    Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
