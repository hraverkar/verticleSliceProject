namespace hr.ecommerce.com.Products.Common;

public interface IProductRepository
{
    Task AddProductAsync(Product product);
    Task<Product?> GetProductByIdAsync(Guid productId);
}