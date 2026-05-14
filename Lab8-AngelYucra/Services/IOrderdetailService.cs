using Lab8_AngelYucra.DTOs;

namespace Lab8_AngelYucra.Services;

public interface IOrderdetailService
{
    List<OrderProductDetailDto> GetProductsByOrder(int orderId);
    List<OrderDetailListDto> GetAllOrdersWithDetails();
}
