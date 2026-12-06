using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;

namespace ECommerce.Api.Services;

public class AuditLogService : IAuditLogService
{
    private readonly IAuditLogRepository _auditLogRepository;

    public AuditLogService(IAuditLogRepository auditLogRepository)
    {
        _auditLogRepository = auditLogRepository;
    }

    public Task<List<AuditLog>> GetAllAsync()
    {
        return _auditLogRepository.GetAllAsync();
    }

    public Task<AuditLog?> GetByIdAsync(long id)
    {
        return id <= 0
            ? Task.FromResult<AuditLog?>(null)
            : _auditLogRepository.GetByIdAsync(id);
    }

    public async Task<AuditLog> CreateAsync(AuditLog auditLog)
    {
        if (string.IsNullOrWhiteSpace(auditLog.EntityName))
        {
            throw new ArgumentException("Entity name is required.");
        }

        if (auditLog.EntityName.Length > 50)
        {
            throw new ArgumentException("Entity name cannot exceed 50 characters.");
        }

        if (auditLog.EntityId <= 0)
        {
            throw new ArgumentException("Entity ID must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(auditLog.Action))
        {
            throw new ArgumentException("Action is required.");
        }

        if (auditLog.Action.Length > 20)
        {
            throw new ArgumentException("Action cannot exceed 20 characters.");
        }

        if (auditLog.Details?.Length > 500)
        {
            throw new ArgumentException("Details cannot exceed 500 characters.");
        }

        auditLog.AuditId = 0;
        auditLog.EntityName = auditLog.EntityName.Trim();
        auditLog.Action = auditLog.Action.Trim();
        auditLog.CreatedAt = DateTime.UtcNow;

        return await _auditLogRepository.CreateAsync(auditLog);
    }
}
