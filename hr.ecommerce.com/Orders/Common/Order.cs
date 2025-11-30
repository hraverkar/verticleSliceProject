using System;

namespace hr.ecommerce.com.Orders.Common;

public class Order
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string CustomerName { get; set; } = string.Empty;
    public double TotalAmount { get; set; } = 0.0;
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
}
