using Lab8_AngelYucra.DTOs;
using Lab8_AngelYucra.Models;
using Lab8_AngelYucra.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab8_AngelYucra.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet("Cantidad_Total")]
    public ActionResult<OrderTotalQuantityDto> GetTotalQuantityByOrder([FromQuery] int orderId)
    {
        var totalQuantity = _orderService.GetTotalQuantityByOrder(orderId);

        if (totalQuantity == null)
        {
            return NotFound("La orden no existe.");
        }

        return Ok(totalQuantity);
    }

    [HttpGet("DespuesDe")]
    public ActionResult<List<Order>> GetOrdersAfterDate([FromQuery] DateTime orderDate)
    {
        var orders = _orderService.GetOrdersAfterDate(orderDate);

        if (orders.Count == 0)
        {
            return NotFound("No hay pedidos despues de la fecha ingresada.");
        }

        return Ok(orders);
    }

    [HttpGet("ProductosPorCliente")]
    public ActionResult<List<string>> GetProductsByClientId([FromQuery] int clientId)
    {
        var products = _orderService.GetProductsByClientId(clientId);

        if (products.Count == 0)
        {
            return NotFound("No hay productos vendidos a ese cliente.");
        }

        return Ok(products);
    }
}
