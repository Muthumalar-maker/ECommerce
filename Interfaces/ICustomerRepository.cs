using ECommerce.Api.Models;

namespace ECommerce.Api.Interfaces;

public interface ICustomerRepository
{
    Task<List<Customer>> GetAllAsync();

    Task<Customer?> GetByIdAsync(int id);

    Task<Customer> CreateAsync(Customer customer);

    Task<bool> UpdateAsync(Customer customer);

    Task<bool> DeleteAsync(int id);

    Task<bool> ExistsAsync(int id);

    Task<bool> EmailExistsAsync(string email, int? excludedCustomerId = null);

    Task<bool> HasOrdersAsync(int customerId);
}
