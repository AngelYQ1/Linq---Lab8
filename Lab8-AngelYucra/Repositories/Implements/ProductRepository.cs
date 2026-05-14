using Lab8_AngelYucra.Models;

namespace Lab8_AngelYucra.Repositories.Implements;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(Lab8dbContext context) : base(context)
    {
    }

    public List<Product> GetProductsByPrice(decimal price)
    {
        return _context.Products
            .Where(product => product.Price > price)
            .ToList();
    }

    public Product? GetMostExpensiveProduct()
    {
        return _context.Products
            .OrderByDescending(product => product.Price)
            .FirstOrDefault();
    }

    public decimal GetAveragePrice()
    {
        return _context.Products
            .Average(product => product.Price);
    }

    public List<Product> GetProductsWithoutDescription()
    {
        return _context.Products
            .Where(product => string.IsNullOrEmpty(product.Description))
            .ToList();
    }
}
