using Lab8_AngelYucra.DTOs;
using Lab8_AngelYucra.Models;

namespace Lab8_AngelYucra.Services;

public interface IOrderService
{
    OrderTotalQuantityDto? GetTotalQuantityByOrder(int orderId);
    List<Order> GetOrdersAfterDate(DateTime orderDate);
    List<string> GetProductsByClientId(int clientId);
}
