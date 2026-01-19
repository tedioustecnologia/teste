using MediatR; 

using OrderService.Application.Common.Interfaces;
using OrderService.Application.Common.Models;
using OrderService.Application.Events; 
using OrderService.Domain.Constants;
using OrderService.Domain.Entities;

namespace OrderService.Application.Orders.Commands.CreateOrder;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Result<Guid>>
{
    private readonly IOrderWriteRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IMessagePublisher _messagePublisher;

    public CreateOrderCommandHandler(
        IOrderWriteRepository orderRepository,
        IProductRepository productRepository,
        IMessagePublisher messagePublisher)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _messagePublisher = messagePublisher;
    }

    public async Task<Result<Guid>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        if (request.Items == null || !request.Items.Any())
        {
            return Result<Guid>.Failure(new Error("Validation", "Order must have at least one item."));
        }

        var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await _productRepository.GetByIdsAsync(productIds, cancellationToken);

        if (products.Count != productIds.Count)
        {
            var missingIds = productIds.Except(products.Select(p => p.Id));
            return Result<Guid>.Failure(new Error("Validation", $"One or more products not found: {string.Join(", ", missingIds)}"));
        }

        var order = new Order(SystemConstants.FixedCustomerId);

        foreach (var itemDto in request.Items)
        {
            var product = products.First(p => p.Id == itemDto.ProductId);

            try
            {
                order.AddItem(product.Id, product.Name, product.Price, itemDto.Quantity);
            }
            catch (ArgumentException ex)
            {
                return Result<Guid>.Failure(new Error("Validation", ex.Message));
            }
        }

        await _orderRepository.AddAsync(order, cancellationToken);

        
        await _messagePublisher.PublishAsync("order-events", "order.created", new OrderCreatedEvent(order.Id));

        return Result<Guid>.Success(order.Id);
    }
}
