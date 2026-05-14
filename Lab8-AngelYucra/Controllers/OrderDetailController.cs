using Lab8_AngelYucra.DTOs;
using Lab8_AngelYucra.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab8_AngelYucra.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderDetailController : ControllerBase
{
    private readonly IOrderdetailService _orderdetailService;

    public OrderDetailController(IOrderdetailService orderdetailService)
    {
        _orderdetailService = orderdetailService;
    }

    [HttpGet("Productos_Orden")]
    public ActionResult<List<OrderProductDetailDto>> GetProductsByOrder([FromQuery] int orderId)
    {
        var details = _orderdetailService.GetProductsByOrder(orderId);

        if (details.Count == 0)
        {
            return NotFound("La orden no tiene productos.");
        }

        return Ok(details);
    }

    [HttpGet("TodosPedidosDetalles")]
    public ActionResult<List<OrderDetailListDto>> GetAllOrdersWithDetails()
    {
        var details = _orderdetailService.GetAllOrdersWithDetails();

        if (details.Count == 0)
        {
            return NotFound("No hay detalles de pedidos registrados.");
        }

        return Ok(details);
    }
}
