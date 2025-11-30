using hr.ecommerce.com.Common;
using hr.ecommerce.com.Orders.Common;
using MediatR;

namespace hr.ecommerce.com.Orders.GetOrder;

public class GetOrderHandler : IRequestHandler<GetOrderQuery, GetOrderResponse>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrderHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<GetOrderResponse> Handle(GetOrderQuery request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetOrderByIdAsync(request.Id);
        if (order == null)
        {
            throw new NotFoundException($"Order with id {request.Id} not found");
        }

        return new GetOrderResponse()
        {
            Id = order.Id,
            CustomerName = order.CustomerName,
            TotalAmount = order.TotalAmount,
            OrderDate = order.OrderDate
        };
    }
}

