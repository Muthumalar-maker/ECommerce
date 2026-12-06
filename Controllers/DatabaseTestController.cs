
using ECommerce.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/database-test")]
public class DatabaseTestController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public DatabaseTestController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("connection")]
    public async Task<IActionResult> CheckConnection()
    {
        try
        {
            bool isConnected = await _context.Database.CanConnectAsync();

            if (isConnected)
            {
                return Ok(new
                {
                    message = "Database connection successful!",
                    database = "ECommerceDB",
                    status = "Connected"
                });
            }

            return StatusCode(500, new
            {
                message = "Unable to connect to the database.",
                status = "Disconnected"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Database connection failed.",
                error = ex.Message
            });
        }
    }
}
