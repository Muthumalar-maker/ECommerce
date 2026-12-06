using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    // GET: api/customers
    [HttpGet]
    public async Task<IActionResult> GetCustomers()
    {
        var customers = await _customerService.GetAllAsync();
        return Ok(customers.Select(ToResponse));
    }

    // GET: api/customers/1
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCustomerById(int id)
    {
        var customer = await _customerService.GetByIdAsync(id);

        if (customer is null)
        {
            return NotFound(new { message = "Customer not found." });
        }

        return Ok(ToResponse(customer));
    }

    // POST: api/customers
    [HttpPost]
    public async Task<IActionResult> CreateCustomer([FromBody] Customer customer)
    {
        try
        {
            var createdCustomer = await _customerService.CreateAsync(customer);
            return CreatedAtAction(
                nameof(GetCustomerById),
                new { id = createdCustomer.CustomerId },
                ToResponse(createdCustomer));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // PUT: api/customers/1
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCustomer(
        int id,
        [FromBody] Customer customer)
    {
        try
        {
            var updated = await _customerService.UpdateAsync(id, customer);

            if (!updated)
            {
                return NotFound(new { message = "Customer not found." });
            }

            return Ok(new { message = "Customer updated successfully." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // DELETE: api/customers/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        try
        {
            var deleted = await _customerService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new { message = "Customer not found." });
            }

            return Ok(new { message = "Customer deleted successfully." });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    private static object ToResponse(Customer customer)
    {
        return new
        {
            customer.CustomerId,
            customer.FullName,
            customer.Email,
            customer.Phone,
            customer.Address,
            customer.RegisteredAt,
            customer.IsActive
        };
    }
}
