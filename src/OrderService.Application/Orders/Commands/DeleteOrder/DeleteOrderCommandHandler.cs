using MediatR;

using OrderService.Application.Common.Interfaces;
using OrderService.Application.Common.Models;
using OrderService.Application.Events; 

namespace OrderService.Application.Orders.Commands.DeleteOrder;

public class DeleteOrderCommandHandler : IRequestHandler<DeleteOrderCommand, Result>
{
    private readonly IOrderWriteRepository _orderRepository;
    private readonly IMessagePublisher _messagePublisher;

    public DeleteOrderCommandHandler(IOrderWriteRepository orderRepository, IMessagePublisher messagePublisher)
    {
        _orderRepository = orderRepository;
        _messagePublisher = messagePublisher;
    }

    public async Task<Result> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.Id, cancellationToken);
        if (order == null)
        {
            return Result.Failure(new Error("NotFound", $"Order with ID {request.Id} not found."));
        }

        await _orderRepository.DeleteAsync(order, cancellationToken);

        
        await _messagePublisher.PublishAsync("order-events", "order.deleted", new OrderDeletedEvent(order.Id));

        return Result.Success();
    }
}
