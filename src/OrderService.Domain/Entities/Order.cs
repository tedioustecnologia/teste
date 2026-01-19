using OrderService.Domain.Enums;

namespace OrderService.Domain.Entities;

public class Order
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public DateTime OrderDate { get; private set; }
    public OrderStatus Status { get; private set; }
    public decimal TotalAmount { get; private set; }

    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public Order(Guid customerId)
    {
        Id = Guid.NewGuid();
        CustomerId = customerId;
        OrderDate = DateTime.UtcNow;
        Status = OrderStatus.Created;
    }

    
    protected Order()
    { }

    public void AddItem(Guid productId, string productName, decimal unitPrice, int quantity)
    {
        var item = new OrderItem(productId, productName, unitPrice, quantity);
        _items.Add(item);
        CalculateTotalAmount();
    }

    public void ReplaceItems(List<OrderItem> newItems)
    {
        if (newItems == null || !newItems.Any())
            throw new ArgumentException("Order must have at least one item.", nameof(newItems));

        _items.Clear();
        _items.AddRange(newItems);
        CalculateTotalAmount();
    }

    public void UpdateStatus(OrderStatus status)
    {
        Status = status;
    }

    private void CalculateTotalAmount()
    {
        TotalAmount = _items.Sum(i => i.TotalPrice);
    }
}
