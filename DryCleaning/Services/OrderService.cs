
using DryCleaning.Data;
using DryCleaning.Models;

namespace DryCleaning.Services;

public class OrderService
{
    private readonly OrderRepository repository;
    private readonly OrderValidator validator;

    public OrderService(
        OrderRepository repository,
        OrderValidator validator)
    {
        this.repository = repository;
        this.validator = validator;
    }

    public void CreateOrder(
        string ownerName,
        string itemDescription,
        string serviceType,
        DateTime acceptanceDate,
        decimal cost)
    {
        if (!validator.TryValidate(
            ownerName,
            itemDescription,
            serviceType,
            cost,
            out string error))
        {
            throw new ArgumentException(error);
        }

        var order = new Order
        {
            OwnerName = ownerName.Trim(),
            ItemDescription = itemDescription.Trim(),
            ServiceType = serviceType,
            AcceptanceDate = acceptanceDate,
            Cost = cost
        };

        repository.Add(order);
    }

    public List<Order> GetOrders()
    {
        return repository.GetAll();
    }

    public decimal GetTotalCost()
{
    return repository.GetAll().Sum(order => order.Cost);
}
}
