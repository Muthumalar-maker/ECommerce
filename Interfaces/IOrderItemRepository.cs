using ECommerce.Api.Models;

namespace ECommerce.Api.Interfaces;

public interface IOrderItemRepository
{
    Task<List<OrderItem>> GetAllAsync();

    Task<OrderItem?> GetByIdAsync(int id);

    Task<OrderItem> CreateAsync(OrderItem orderItem);

    Task<bool> UpdateAsync(int id, int quantity);

    Task<bool> DeleteAsync(int id);
}
