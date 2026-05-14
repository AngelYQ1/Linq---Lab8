using Lab8_AngelYucra.DTOs;
using Lab8_AngelYucra.Models;

namespace Lab8_AngelYucra.Repositories;

public interface IOrderdetailRepository : IGenericRepository<Orderdetail>
{
    List<OrderProductDetailDto> GetProductsByOrder(int orderId);
    List<OrderDetailListDto> GetAllOrdersWithDetails();
}
