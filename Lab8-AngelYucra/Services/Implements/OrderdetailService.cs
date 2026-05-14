using Lab8_AngelYucra.DTOs;
using Lab8_AngelYucra.Repositories;

namespace Lab8_AngelYucra.Services.Implements;

public class OrderdetailService : IOrderdetailService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderdetailService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public List<OrderProductDetailDto> GetProductsByOrder(int orderId)
    {
        return _unitOfWork.Orderdetails.GetProductsByOrder(orderId);
    }

    public List<OrderDetailListDto> GetAllOrdersWithDetails()
    {
        return _unitOfWork.Orderdetails.GetAllOrdersWithDetails();
    }
}
