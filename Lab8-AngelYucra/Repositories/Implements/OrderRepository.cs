using Lab8_AngelYucra.DTOs;
using Lab8_AngelYucra.Models;

namespace Lab8_AngelYucra.Repositories.Implements;

public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(Lab8dbContext context) : base(context)
    {
    }

    public OrderTotalQuantityDto? GetTotalQuantityByOrder(int orderId)
    {
        var orderExists = _context.Orders.Any(order => order.OrderId == orderId);

        if (!orderExists)
        {
            return null;
        }

        var totalQuantity = _context.Orderdetails
            .Where(orderdetail => orderdetail.OrderId == orderId)
            .Select(orderdetail => orderdetail.Quantity)
            .Sum(quantity => (int?)quantity) ?? 0;

        return new OrderTotalQuantityDto
        {
            OrderId = orderId,
            TotalQuantity = totalQuantity
        };
    }

    public List<Order> GetOrdersAfterDate(DateTime orderDate)
    {
        return _context.Orders
            .Where(order => order.OrderDate > orderDate)
            .ToList();
    }

    public List<string> GetProductsByClientId(int clientId)
    {
        return _context.Orders
            .Where(order => order.ClientId == clientId)
            .SelectMany(order => order.Orderdetails)
            .Select(orderdetail => orderdetail.Product.Name)
            .Distinct()
            .ToList();
    }
}
