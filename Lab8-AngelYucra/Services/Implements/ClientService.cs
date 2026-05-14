using Lab8_AngelYucra.Models;
using Lab8_AngelYucra.Repositories;
using Lab8_AngelYucra.DTOs;

namespace Lab8_AngelYucra.Services.Implements;

public class ClientService : IClientService
{
    private readonly IUnitOfWork _unitOfWork;

    public ClientService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public List<Client> GetClientsByName(string name)
    {
        return _unitOfWork.Clients.GetClientsByName(name);
    }

    public ClientOrderCountDto? GetClientWithMostOrders()
    {
        return _unitOfWork.Clients.GetClientWithMostOrders();
    }

    public List<string> GetClientsByProductId(int productId)
    {
        return _unitOfWork.Clients.GetClientsByProductId(productId);
    }
}
