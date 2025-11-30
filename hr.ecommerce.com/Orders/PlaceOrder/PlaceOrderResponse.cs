namespace hr.ecommerce.com.Orders.PlaceOrder;

public record PlaceOrderResponse
{
    Guid OrderId { get; set; }
    string? CustomerName { get; set; }
}