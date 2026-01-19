using System.Data;

using Dapper;

using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

using OrderService.Application.Common.Interfaces;
using OrderService.Application.Common.Models;
using OrderService.Domain.Enums;

namespace OrderService.Infrastructure.Persistence.Services;

public class OrderProjectionService : IOrderProjectionService
{
    private readonly string _connectionString;

    public OrderProjectionService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new ArgumentNullException(nameof(configuration), "DefaultConnection string is missing.");
    }

    private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

    public async Task<OrderReadModel?> GetOrderForProjectionAsync(Guid orderId, CancellationToken cancellationToken)
    {
        using var connection = CreateConnection();

        const string sql = @"
            SELECT
                o.Id, o.OrderDate, o.Status, o.TotalAmount,
                oi.ProductId, oi.ProductName, oi.Quantity, oi.UnitPrice, oi.TotalPrice
            FROM Orders o
            LEFT JOIN OrderItem oi ON o.Id = oi.OrderId
            WHERE o.Id = @OrderId";

        var orderDictionary = new Dictionary<Guid, OrderReadModel>();

        var result = await connection.QueryAsync<dynamic>(sql, new { OrderId = orderId });

        foreach (var row in result)
        {
            Guid id = row.Id;
            if (!orderDictionary.TryGetValue(id, out var order))
            {
                order = new OrderReadModel
                {
                    Id = id,
                    OrderDate = row.OrderDate,
                    Status = ((OrderStatus)row.Status).ToString(),
                    TotalAmount = row.TotalAmount,
                    Items = new List<OrderItemReadModel>()
                };
                orderDictionary.Add(order.Id, order);
            }

            if (row.ProductId != null)
            {
                order.Items.Add(new OrderItemReadModel
                {
                    ProductId = row.ProductId,
                    ProductName = row.ProductName,
                    Quantity = row.Quantity,
                    UnitPrice = row.UnitPrice,
                    TotalPrice = row.TotalPrice
                });
            }
        }

        return orderDictionary.Values.FirstOrDefault();
    }
}
