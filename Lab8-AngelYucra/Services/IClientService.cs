using Lab8_AngelYucra.Models;
using Lab8_AngelYucra.DTOs;

namespace Lab8_AngelYucra.Services;

public interface IClientService
{
    List<Client> GetClientsByName(string name);
    ClientOrderCountDto? GetClientWithMostOrders();
    List<string> GetClientsByProductId(int productId);
}
