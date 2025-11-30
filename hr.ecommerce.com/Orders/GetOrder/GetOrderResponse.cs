namespace hr.ecommerce.com.Orders.GetOrder;

public record GetOrderResponse
{
    public Guid Id { get; set; }
    public string? CustomerName { get;set; }
    public double TotalAmount { get;set; }
    public DateTime OrderDate { get; set; }
}