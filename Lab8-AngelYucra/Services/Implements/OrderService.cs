using Lab8_AngelYucra.DTOs;
using Lab8_AngelYucra.Models;
using Lab8_AngelYucra.Repositories;

namespace Lab8_AngelYucra.Services.Implements;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public OrderTotalQuantityDto? GetTotalQuantityByOrder(int orderId)
    {
        return _unitOfWork.Orders.GetTotalQuantityByOrder(orderId);
    }

    public List<Order> GetOrdersAfterDate(DateTime orderDate)
    {
        return _unitOfWork.Orders.GetOrdersAfterDate(orderDate);
    }

    public List<string> GetProductsByClientId(int clientId)
    {
        return _unitOfWork.Orders.GetProductsByClientId(clientId);
    }
}
