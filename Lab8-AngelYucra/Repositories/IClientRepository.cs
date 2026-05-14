using Lab8_AngelYucra.Models;
using Lab8_AngelYucra.DTOs;

namespace Lab8_AngelYucra.Repositories;

public interface IClientRepository : IGenericRepository<Client>
{
    List<Client> GetClientsByName(string name);
    ClientOrderCountDto? GetClientWithMostOrders();
    List<string> GetClientsByProductId(int productId);
}
