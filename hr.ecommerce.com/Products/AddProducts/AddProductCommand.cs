using System;
using MediatR;

namespace hr.ecommerce.com.Products.AddProducts;

public record AddProductCommand(string Name, double Price, string Description): IRequest<AddProductResponse>;
