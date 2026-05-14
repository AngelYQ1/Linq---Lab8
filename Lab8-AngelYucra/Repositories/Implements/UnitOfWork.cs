using Lab8_AngelYucra.Models;

namespace Lab8_AngelYucra.Repositories.Implements;

public class UnitOfWork : IUnitOfWork
{
    private readonly Lab8dbContext _context;

    public UnitOfWork(
        Lab8dbContext context,
        IClientRepository clientRepository,
        IProductRepository productRepository,
        IOrderdetailRepository orderdetailRepository,
        IOrderRepository orderRepository)
    {
        _context = context;
        Clients = clientRepository;
        Products = productRepository;
        Orderdetails = orderdetailRepository;
        Orders = orderRepository;
    }

    public IClientRepository Clients { get; }
    public IProductRepository Products { get; }
    public IOrderdetailRepository Orderdetails { get; }
    public IOrderRepository Orders { get; }

    public int Save()
    {
        return _context.SaveChanges();
    }
}
