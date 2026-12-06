using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuditLogsController : ControllerBase
{
    private readonly IAuditLogService _auditLogService;

    public AuditLogsController(IAuditLogService auditLogService)
    {
        _auditLogService = auditLogService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAuditLogs()
    {
        return Ok(await _auditLogService.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAuditLogById(long id)
    {
        var auditLog = await _auditLogService.GetByIdAsync(id);

        if (auditLog is null)
        {
            return NotFound(new { message = "Audit log not found." });
        }

        return Ok(auditLog);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAuditLog([FromBody] AuditLog auditLog)
    {
        try
        {
            var createdAuditLog = await _auditLogService.CreateAsync(auditLog);
            return CreatedAtAction(
                nameof(GetAuditLogById),
                new { id = createdAuditLog.AuditId },
                createdAuditLog);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
