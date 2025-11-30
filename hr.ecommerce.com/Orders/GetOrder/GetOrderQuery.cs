using MediatR;

namespace hr.ecommerce.com.Orders.GetOrder;

public record GetOrderQuery(Guid Id) : IRequest<GetOrderResponse>;