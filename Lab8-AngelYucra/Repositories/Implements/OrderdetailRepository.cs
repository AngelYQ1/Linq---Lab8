using Lab8_AngelYucra.DTOs;
using Lab8_AngelYucra.Models;

namespace Lab8_AngelYucra.Repositories.Implements;

public class OrderdetailRepository : GenericRepository<Orderdetail>, IOrderdetailRepository
{
    public OrderdetailRepository(Lab8dbContext context) : base(context)
    {
    }

    public List<OrderProductDetailDto> GetProductsByOrder(int orderId)
    {
        return _context.Orderdetails
            .Where(orderdetail => orderdetail.OrderId == orderId)
            .Select(orderdetail => new OrderProductDetailDto
            {
                ProductName = orderdetail.Product.Name,
                Quantity = orderdetail.Quantity
            })
            .ToList();
    }

    public List<OrderDetailListDto> GetAllOrdersWithDetails()
    {
        return _context.Orderdetails
            .Select(orderdetail => new OrderDetailListDto
            {
                OrderId = orderdetail.OrderId,
                ProductName = orderdetail.Product.Name,
                Quantity = orderdetail.Quantity
            })
            .ToList();
    }
}
