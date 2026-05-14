using Lab8_AngelYucra.DTOs;
using Lab8_AngelYucra.Models;
using Lab8_AngelYucra.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab8_AngelYucra.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet("PrecioMayor")]
    public ActionResult<List<Product>> GetProductsByPrice([FromQuery] decimal price)
    {
        var products = _productService.GetProductsByPrice(price);

        if (products.Count == 0)
        {
            return NotFound("No hay productos con un precio mayor al valor ingresado.");
        }

        return Ok(products);
    }

    [HttpGet("MasCaro")]
    public ActionResult<Product> GetMostExpensiveProduct()
    {
        var product = _productService.GetMostExpensiveProduct();

        if (product == null)
        {
            return NotFound("No hay productos registrados.");
        }

        return Ok(product);
    }

    [HttpGet("PromedioPrecio")]
    public ActionResult<ProductAveragePriceDto> GetAveragePrice()
    {
        var averagePrice = _productService.GetAveragePrice();

        return Ok(new ProductAveragePriceDto
        {
            AveragePrice = averagePrice
        });
    }

    [HttpGet("SinDescripcion")]
    public ActionResult<List<Product>> GetProductsWithoutDescription()
    {
        var products = _productService.GetProductsWithoutDescription();

        if (products.Count == 0)
        {
            return NotFound("No hay productos sin descripcion.");
        }

        return Ok(products);
    }
}
