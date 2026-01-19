using System.Text;
using System.Text.Json;

using Microsoft.Extensions.Options;

using OrderService.Application.Common.Interfaces;
using OrderService.Infrastructure.Persistence.Settings;

using RabbitMQ.Client;

namespace OrderService.Infrastructure.Messaging;

public class RabbitMQPublisher : IMessagePublisher
{
    private readonly RabbitMQ.Client.ConnectionFactory _factory;
    private readonly RabbitMQSettings _rabbitMQSettings;

    public RabbitMQPublisher(IOptions<RabbitMQSettings> rabbitMQSettings)
    {
        _rabbitMQSettings = rabbitMQSettings.Value;
        _factory = new RabbitMQ.Client.ConnectionFactory() { HostName = _rabbitMQSettings.HostName };
    }

    public Task PublishAsync<T>(string exchange, string routingKey, T message)
    {
        using var connection = _factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.ExchangeDeclare(exchange: exchange, type: ExchangeType.Topic);

        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);

        channel.BasicPublish(exchange: exchange,
                             routingKey: routingKey,
                             basicProperties: null,
                             body: body);
        return Task.CompletedTask;
    }
}
