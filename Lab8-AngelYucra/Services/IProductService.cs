using Lab8_AngelYucra.Models;

namespace Lab8_AngelYucra.Services;

public interface IProductService
{
    List<Product> GetProductsByPrice(decimal price);
    Product? GetMostExpensiveProduct();
    decimal GetAveragePrice();
    List<Product> GetProductsWithoutDescription();
}
