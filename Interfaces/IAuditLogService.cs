using ECommerce.Api.Models;

namespace ECommerce.Api.Interfaces;

public interface IAuditLogService
{
    Task<List<AuditLog>> GetAllAsync();

    Task<AuditLog?> GetByIdAsync(long id);

    Task<AuditLog> CreateAsync(AuditLog auditLog);
}
