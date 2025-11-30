using System;
using MediatR;

namespace hr.ecommerce.com.Products.GetOrders;

public record GetProductQuery(Guid Id) : IRequest<GetProductResponse>;
