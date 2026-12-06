using ECommerce.Api.Models;

namespace ECommerce.Api.Interfaces;

public interface IOrderItemService
{
    Task<List<OrderItem>> GetAllAsync();

    Task<OrderItem?> GetByIdAsync(int id);

    Task<OrderItem> CreateAsync(OrderItem orderItem);

    Task<bool> UpdateAsync(int id, OrderItem orderItem);

    Task<bool> DeleteAsync(int id);
}
