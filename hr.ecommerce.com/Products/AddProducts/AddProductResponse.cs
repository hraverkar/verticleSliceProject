using System;

namespace hr.ecommerce.com.Products.AddProducts;

public record AddProductResponse
{
    public Guid Id {get;set;}
    public string? Name {get;set;}
    public string? Description {get;set;}
    
}
