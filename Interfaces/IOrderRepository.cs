
using ECommerce.Api.Models;

namespace ECommerce.Api.Interfaces;

public interface IOrderRepository
{
    Task<List<Order>> GetAllAsync();

    Task<Order?> GetByIdAsync(int id);

    Task<Order> CreateAsync(Order order);

    Task<bool> UpdateAsync(Order order);

    Task<bool> DeleteAsync(int id);

    Task<bool> ExistsAsync(int id);

    Task<bool> CustomerExistsAsync(int customerId);

    Task<bool> HasOrderItemsAsync(int orderId);

    Task<bool> CancelAsync(int id);
}
