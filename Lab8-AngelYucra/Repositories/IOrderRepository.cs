using Lab8_AngelYucra.DTOs;
using Lab8_AngelYucra.Models;

namespace Lab8_AngelYucra.Repositories;

public interface IOrderRepository : IGenericRepository<Order>
{
    OrderTotalQuantityDto? GetTotalQuantityByOrder(int orderId);
    List<Order> GetOrdersAfterDate(DateTime orderDate);
    List<string> GetProductsByClientId(int clientId);
}
