using System.ComponentModel.DataAnnotations;
using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;

namespace ECommerce.Api.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public Task<List<Customer>> GetAllAsync()
    {
        return _customerRepository.GetAllAsync();
    }

    public Task<Customer?> GetByIdAsync(int id)
    {
        return id <= 0
            ? Task.FromResult<Customer?>(null)
            : _customerRepository.GetByIdAsync(id);
    }

    public async Task<Customer> CreateAsync(Customer customer)
    {
        ValidateCustomer(customer);

        customer.Email = customer.Email.Trim().ToLowerInvariant();
        if (await _customerRepository.EmailExistsAsync(customer.Email))
        {
            throw new InvalidOperationException("A customer with this email already exists.");
        }

        customer.CustomerId = 0;
        customer.RegisteredAt = DateTime.UtcNow;
        customer.IsActive = true;
        customer.Orders = new List<Order>();

        return await _customerRepository.CreateAsync(customer);
    }

    public async Task<bool> UpdateAsync(int id, Customer customer)
    {
        if (id <= 0)
        {
            return false;
        }

        if (id != customer.CustomerId)
        {
            throw new ArgumentException("URL customer ID and body customer ID must match.");
        }

        ValidateCustomer(customer);

        var existingCustomer = await _customerRepository.GetByIdAsync(id);
        if (existingCustomer is null)
        {
            return false;
        }

        var email = customer.Email.Trim().ToLowerInvariant();
        if (await _customerRepository.EmailExistsAsync(email, id))
        {
            throw new InvalidOperationException("Another customer is already using this email.");
        }

        existingCustomer.FullName = customer.FullName.Trim();
        existingCustomer.Email = email;
        existingCustomer.Phone = customer.Phone;
        existingCustomer.Address = customer.Address;
        existingCustomer.IsActive = customer.IsActive;

        return await _customerRepository.UpdateAsync(existingCustomer);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (id <= 0 || !await _customerRepository.ExistsAsync(id))
        {
            return false;
        }

        if (await _customerRepository.HasOrdersAsync(id))
        {
            throw new InvalidOperationException(
                "Cannot delete this customer because orders are associated with this customer.");
        }

        return await _customerRepository.DeleteAsync(id);
    }

    private static void ValidateCustomer(Customer customer)
    {
        if (string.IsNullOrWhiteSpace(customer.FullName))
        {
            throw new ArgumentException("Full name is required.");
        }

        if (customer.FullName.Length > 100)
        {
            throw new ArgumentException("Full name cannot exceed 100 characters.");
        }

        if (string.IsNullOrWhiteSpace(customer.Email) ||
            !new EmailAddressAttribute().IsValid(customer.Email.Trim()))
        {
            throw new ArgumentException("A valid email address is required.");
        }

        if (customer.Email.Length > 255)
        {
            throw new ArgumentException("Email cannot exceed 255 characters.");
        }

        if (customer.Phone?.Length > 20)
        {
            throw new ArgumentException("Phone cannot exceed 20 characters.");
        }

        if (customer.Address?.Length > 300)
        {
            throw new ArgumentException("Address cannot exceed 300 characters.");
        }
    }
}
