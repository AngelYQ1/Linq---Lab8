using Lab8_AngelYucra.Models;
using Lab8_AngelYucra.DTOs;

namespace Lab8_AngelYucra.Repositories.Implements;

public class ClientRepository : GenericRepository<Client>, IClientRepository
{
    public ClientRepository(Lab8dbContext context) : base(context)
    {
    }

    public List<Client> GetClientsByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return new List<Client>();
        }

        return _context.Clients
            .Where(client => client.Name.Contains(name))
            .ToList();
    }

    public ClientOrderCountDto? GetClientWithMostOrders()
    {
        return _context.Orders
            .GroupBy(order => new { order.ClientId, order.Client.Name })
            .OrderByDescending(group => group.Count())
            .Select(group => new ClientOrderCountDto
            {
                ClientId = group.Key.ClientId,
                ClientName = group.Key.Name,
                OrderCount = group.Count()
            })
            .FirstOrDefault();
    }

    public List<string> GetClientsByProductId(int productId)
    {
        return _context.Orderdetails
            .Where(orderdetail => orderdetail.ProductId == productId)
            .Select(orderdetail => orderdetail.Order.Client.Name)
            .Distinct()
            .ToList();
    }
}
