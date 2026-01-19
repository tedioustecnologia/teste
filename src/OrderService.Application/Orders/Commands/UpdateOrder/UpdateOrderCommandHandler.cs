using MediatR;

using OrderService.Application.Common.Interfaces;
using OrderService.Application.Common.Models;
using OrderService.Application.Events; 
using OrderService.Domain.Entities;

namespace OrderService.Application.Orders.Commands.UpdateOrder;

public class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderCommand, Result>
{
    private readonly IOrderWriteRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IMessagePublisher _messagePublisher;

    public UpdateOrderCommandHandler(
        IOrderWriteRepository orderRepository,
        IProductRepository productRepository,
        IMessagePublisher messagePublisher)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _messagePublisher = messagePublisher;
    }

    public async Task<Result> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.Id, cancellationToken);
        if (order == null)
        {
            return Result.Failure(new Error("NotFound", $"Order with ID {request.Id} not found."));
        }

        if (request.Items == null || !request.Items.Any())
        {
            return Result.Failure(new Error("Validation", "Order must have at least one item."));
        }

        var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await _productRepository.GetByIdsAsync(productIds, cancellationToken);

        if (products.Count != productIds.Count)
        {
            var missingIds = productIds.Except(products.Select(p => p.Id));
            return Result.Failure(new Error("Validation", $"One or more products not found: {string.Join(", ", missingIds)}"));
        }

        var newItems = new List<OrderItem>();
        foreach (var itemDto in request.Items)
        {
            var product = products.First(p => p.Id == itemDto.ProductId);
            try
            {
                var item = new OrderItem(product.Id, product.Name, product.Price, itemDto.Quantity);
                newItems.Add(item);
            }
            catch (ArgumentException ex)
            {
                return Result.Failure(new Error("Validation", ex.Message));
            }
        }

        order.ReplaceItems(newItems);

        if (request.Status.HasValue)
        {
            order.UpdateStatus(request.Status.Value);
        }

        await _orderRepository.UpdateAsync(order, cancellationToken);

        
        await _messagePublisher.PublishAsync("order-events", "order.updated", new OrderUpdatedEvent(order.Id));

        return Result.Success();
    }
}
