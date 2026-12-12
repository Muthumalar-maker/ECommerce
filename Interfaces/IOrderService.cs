
using ECommerce.Api.Models;

namespace ECommerce.Api.Interfaces;

public interface IOrderService
{
    Task<List<Order>> GetAllAsync();

    Task<Order?> GetByIdAsync(int id);

    Task<Order> CreateAsync(Order order);

    Task<bool> UpdateAsync(int id, Order order);

    Task<bool> DeleteAsync(int id);

    Task<bool> CancelAsync(int id);
}
