using Microsoft.Extensions.Options;

using MongoDB.Driver;

using OrderService.Application.Common.Interfaces;
using OrderService.Application.Common.Models;
using OrderService.Infrastructure.Persistence.Settings;

namespace OrderService.Infrastructure.Persistence.Repositories;

public class OrderReadRepository : IOrderReadRepository
{
    private readonly IMongoCollection<OrderReadModel> _orders;

    public OrderReadRepository(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        var database = client.GetDatabase(settings.Value.DatabaseName);
        _orders = database.GetCollection<OrderReadModel>("orders_read");
    }

    public async Task<List<OrderReadModel>> GetAllAsync(int page, int pageSize, string? status, CancellationToken cancellationToken)
    {
        var builder = Builders<OrderReadModel>.Filter;
        var filter = builder.Empty;

        if (!string.IsNullOrEmpty(status))
        {
            filter = builder.Eq(o => o.Status, status);
        }

        return await _orders.Find(filter)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<OrderReadModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var filter = Builders<OrderReadModel>.Filter.Eq(o => o.Id, id);
        return await _orders.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task UpsertAsync(OrderReadModel order, CancellationToken cancellationToken)
    {
        var filter = Builders<OrderReadModel>.Filter.Eq(o => o.Id, order.Id);
        await _orders.DeleteOneAsync(filter, cancellationToken);
        await _orders.InsertOneAsync(order, null, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var filter = Builders<OrderReadModel>.Filter.Eq(o => o.Id, id);
        await _orders.DeleteOneAsync(filter, cancellationToken);
    }
}
