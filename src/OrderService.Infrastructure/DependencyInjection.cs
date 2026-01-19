using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using OrderService.Application.Common.Interfaces;
using OrderService.Infrastructure.Messaging; 
using OrderService.Infrastructure.Persistence;
using OrderService.Infrastructure.Persistence.Repositories;
using OrderService.Infrastructure.Persistence.Services;
using OrderService.Infrastructure.Persistence.Settings;

using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace OrderService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

        services.AddDbContext<OrderDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.Configure<MongoDbSettings>(
            configuration.GetSection("MongoDbSettings"));

        
        services.Configure<RabbitMQSettings>(
            configuration.GetSection("RabbitMQSettings"));
        services.AddSingleton<IMessagePublisher, RabbitMQPublisher>(); 

        services.AddScoped<IOrderWriteRepository, OrderWriteRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IOrderReadRepository, OrderReadRepository>();
        services.AddScoped<IOrderProjectionService, OrderProjectionService>();

        return services;
    }
}
