using System;
using hr.ecommerce.com.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace hr.ecommerce.com.Orders.Common;

public class OrderRepository(AppDbContext dbContext) : IOrderRepository
{
    private readonly AppDbContext _dbContext = dbContext;

    public async Task AddOrderAsync(Order order)
    {
        await _dbContext.Set<Order>().AddAsync(order);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<Order?> GetOrderByIdAsync(Guid orderId)
    {
        return await _dbContext.Set<Order>().FindAsync(orderId);
    }
}
