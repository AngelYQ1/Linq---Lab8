using Lab8_AngelYucra.Models;

namespace Lab8_AngelYucra.Repositories;

public interface IProductRepository : IGenericRepository<Product>
{
    List<Product> GetProductsByPrice(decimal price);
    Product? GetMostExpensiveProduct();
    decimal GetAveragePrice();
    List<Product> GetProductsWithoutDescription();
}
