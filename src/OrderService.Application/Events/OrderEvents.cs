namespace OrderService.Application.Events;

public record OrderCreatedEvent(Guid OrderId);
public record OrderUpdatedEvent(Guid OrderId);
public record OrderDeletedEvent(Guid OrderId);
