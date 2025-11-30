using hr.ecommerce.com.Orders.GetOrder;
using hr.ecommerce.com.Orders.PlaceOrder;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace hr.ecommerce.com.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersControllerController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderCommand command)
    {
        if (command == null)
        {
            return BadRequest("Invalid order details");
        }
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetOrderById), new { id = result }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOrderById(Guid Id)
    {
        var query = new GetOrderQuery(Id);
        var order = await _mediator.Send(query);
        if (order == null)
        {
            return NotFound($"Order with Id {Id} not found");
        }
        return Ok(order);
    }
}
