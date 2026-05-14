using Lab8_AngelYucra.Models;
using Lab8_AngelYucra.Services;
using Lab8_AngelYucra.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Lab8_AngelYucra.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientController : ControllerBase
{
    private readonly IClientService _clientService;

    public ClientController(IClientService clientService)
    {
        _clientService = clientService;
    }

    [HttpGet("Nombre")]
    public ActionResult<List<Client>> GetClientsByName([FromQuery] string name)
    {
        var clients = _clientService.GetClientsByName(name);

        return Ok(clients);
    }

    [HttpGet("MayorNumeroPedidos")]
    public ActionResult<ClientOrderCountDto> GetClientWithMostOrders()
    {
        var client = _clientService.GetClientWithMostOrders();

        if (client == null)
        {
            return NotFound("No hay clientes con pedidos.");
        }

        return Ok(client);
    }

    [HttpGet("ClientesPorProducto")]
    public ActionResult<List<string>> GetClientsByProductId([FromQuery] int productId)
    {
        var clients = _clientService.GetClientsByProductId(productId);

        if (clients.Count == 0)
        {
            return NotFound("No hay clientes que hayan comprado ese producto.");
        }

        return Ok(clients);
    }
}
