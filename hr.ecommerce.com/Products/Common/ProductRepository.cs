using Microsoft.EntityFrameworkCore;
using hr.ecommerce.com.Infrastructure;

namespace hr.ecommerce.com.Products.Common;

public class ProductRepository(AppDbContext dbContext) : IProductRepository
{
    private readonly AppDbContext _dbContext = dbContext;

    public async Task AddProductAsync(Product product)
    {
        _dbContext.Set<Product>().Add(product);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<Product?> GetProductByIdAsync(Guid productId)
    {
        return await _dbContext.Set<Product>().FindAsync(productId);
    }
}