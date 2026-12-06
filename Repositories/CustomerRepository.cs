using ECommerce.Api.Data;
using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly ApplicationDbContext _context;

    public CustomerRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Customer>> GetAllAsync()
    {
        return _context.Customers
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<Customer?> GetByIdAsync(int id)
    {
        return _context.Customers
            .FirstOrDefaultAsync(customer => customer.CustomerId == id);
    }

    public async Task<Customer> CreateAsync(Customer customer)
    {
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return customer;
    }

    public async Task<bool> UpdateAsync(Customer customer)
    {
        _context.Customers.Update(customer);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(item => item.CustomerId == id);

        if (customer is null)
        {
            return false;
        }

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
        return true;
    }

    public Task<bool> ExistsAsync(int id)
    {
        return _context.Customers.AnyAsync(customer => customer.CustomerId == id);
    }

    public Task<bool> EmailExistsAsync(string email, int? excludedCustomerId = null)
    {
        var query = _context.Customers.Where(customer => customer.Email == email);

        if (excludedCustomerId.HasValue)
        {
            query = query.Where(customer => customer.CustomerId != excludedCustomerId.Value);
        }

        return query.AnyAsync();
    }

    public Task<bool> HasOrdersAsync(int customerId)
    {
        return _context.Orders.AnyAsync(order => order.CustomerId == customerId);
    }
}
