using OrderService.Application;
using OrderService.Infrastructure;
using OrderService.Infrastructure.Persistence.Settings;
using OrderService.Projection.Worker;

var builder = Host.CreateApplicationBuilder(args);


builder.Services.Configure<RabbitMQSettings>(
    builder.Configuration.GetSection("RabbitMQSettings"));


builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);


builder.Services.AddHostedService<ProjectionConsumer>(); 

var host = builder.Build();
host.Run();
