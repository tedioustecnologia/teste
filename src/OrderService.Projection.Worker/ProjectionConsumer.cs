using System.Text;
using System.Text.Json;

using Microsoft.Extensions.Options; 

using OrderService.Application.Common.Interfaces;
using OrderService.Infrastructure.Persistence.Settings;

using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace OrderService.Projection.Worker;

public record OrderEvent(Guid OrderId); 

public class ProjectionConsumer : BackgroundService
{
    private readonly ILogger<ProjectionConsumer> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly RabbitMQSettings _rabbitMQSettings;
    private IConnection? _connection;
    private IModel? _channel;

    public ProjectionConsumer(
        ILogger<ProjectionConsumer> logger,
        IOptions<RabbitMQSettings> rabbitMQSettings,
        IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _rabbitMQSettings = rabbitMQSettings.Value;

        InitializeRabbitMQ();
    }

    private void InitializeRabbitMQ()
    {
        var factory = new RabbitMQ.Client.ConnectionFactory() { HostName = _rabbitMQSettings.HostName, DispatchConsumersAsync = true };

        
        int retryCount = 0;
        while (retryCount < 10) 
        {
            try
            {
                _connection = factory.CreateConnection();
                _channel = _connection.CreateModel();

                _channel.ExchangeDeclare(exchange: "order-events", type: ExchangeType.Topic);
                _channel.QueueDeclare(queue: "order-projection-queue", durable: true, exclusive: false, autoDelete: false);
                _channel.QueueBind(queue: "order-projection-queue", exchange: "order-events", routingKey: "order.*");

                _logger.LogInformation("Connected to RabbitMQ and declared queue/exchange.");
                return;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not connect to RabbitMQ. Retrying in 5 seconds...");
                retryCount++;
                Thread.Sleep(5000); 
            }
        }
        _logger.LogError("Failed to connect to RabbitMQ after multiple retries. Projection consumer will not start.");
        throw new Exception("Failed to connect to RabbitMQ.");
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        stoppingToken.ThrowIfCancellationRequested();

        if (_channel is null)
        {
            _logger.LogError("RabbitMQ channel is not available. Projection consumer will not start.");
            return Task.CompletedTask;
        }

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.Received += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            _logger.LogInformation("Received message: {message} with routing key {routingKey}", message, ea.RoutingKey);

            try
            {
                var orderEvent = JsonSerializer.Deserialize<OrderEvent>(message);
                if (orderEvent != null)
                {
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var projectionService = scope.ServiceProvider.GetRequiredService<IOrderProjectionService>();
                        var readRepository = scope.ServiceProvider.GetRequiredService<IOrderReadRepository>();

                        if (ea.RoutingKey == "order.deleted")
                        {
                            await readRepository.DeleteAsync(orderEvent.OrderId, stoppingToken);
                            _logger.LogInformation("Deleted order {OrderId} from read model.", orderEvent.OrderId);
                        }
                        else 
                        {
                            var orderReadModel = await projectionService.GetOrderForProjectionAsync(orderEvent.OrderId, stoppingToken);
                            if (orderReadModel != null)
                            {
                                await readRepository.UpsertAsync(orderReadModel, stoppingToken);
                                _logger.LogInformation("Upserted order {OrderId} to read model.", orderEvent.OrderId);
                            }
                            else
                            {
                                _logger.LogWarning("Order {OrderId} not found for projection, skipping upsert.", orderEvent.OrderId);
                            }
                        }
                    }
                }
                _channel?.BasicAck(ea.DeliveryTag, false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message: {message}", message);
                
                _channel?.BasicNack(ea.DeliveryTag, false, true);
            }
        };

        _channel.BasicConsume(queue: "order-projection-queue", autoAck: false, consumer: consumer);

        return Task.CompletedTask;
    }

    public override void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        base.Dispose();
    }
}
