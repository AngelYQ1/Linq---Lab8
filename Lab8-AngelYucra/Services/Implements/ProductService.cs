using Lab8_AngelYucra.Models;
using Lab8_AngelYucra.Repositories;

namespace Lab8_AngelYucra.Services.Implements;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public List<Product> GetProductsByPrice(decimal price)
    {
        return _unitOfWork.Products.GetProductsByPrice(price);
    }

    public Product? GetMostExpensiveProduct()
    {
        return _unitOfWork.Products.GetMostExpensiveProduct();
    }

    public decimal GetAveragePrice()
    {
        return _unitOfWork.Products.GetAveragePrice();
    }

    public List<Product> GetProductsWithoutDescription()
    {
        return _unitOfWork.Products.GetProductsWithoutDescription();
    }
}
