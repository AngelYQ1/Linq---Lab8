namespace Lab8_AngelYucra.Repositories;

public interface IUnitOfWork
{
    IClientRepository Clients { get; }
    IProductRepository Products { get; }
    IOrderdetailRepository Orderdetails { get; }
    IOrderRepository Orders { get; }
    int Save();
}
