using hr.ecommerce.com.Products.AddProducts;
using hr.ecommerce.com.Products.GetOrders;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace hr.ecommerce.com.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsControllerController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetProductById(Guid Id)
    {
        var query = new GetProductQuery(Id);
        var product = await _mediator.Send(query);
        if (product == null)
        {
            return NotFound($"Prodcut with Id {Id} not found");
        }
        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> AddProduct([FromBody] AddProductCommand command)
    {
        if (command == null)
        {
            return BadRequest("Invalid product details");
        }
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetProductById), new { id = result.Id }, result);
    }
}
