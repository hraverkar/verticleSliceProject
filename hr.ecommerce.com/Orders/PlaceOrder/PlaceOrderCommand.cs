using MediatR;

namespace hr.ecommerce.com.Orders.PlaceOrder;

public record PlaceOrderCommand(string CustomerName, double TotalAmount) : IRequest<PlaceOrderResponse>;