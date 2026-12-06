using ECommerce.Api.Interfaces;
using ECommerce.Api.Models;
using ECommerce.Api.Services;
using Moq;

namespace ECommerce.Tests.Services;

public class AuditLogServiceTests
{
    [Fact]
    public async Task CreateAsync_SetsServerTimestampAndId()
    {
        var repository = new Mock<IAuditLogRepository>();
        repository.Setup(item => item.CreateAsync(It.IsAny<AuditLog>()))
            .ReturnsAsync((AuditLog log) => log);
        var service = new AuditLogService(repository.Object);

        var before = DateTime.UtcNow;
        var log = await service.CreateAsync(new AuditLog
        {
            AuditId = 99,
            EntityName = "Product",
            EntityId = 1,
            Action = "Create"
        });

        Assert.Equal(0, log.AuditId);
        Assert.InRange(log.CreatedAt, before, DateTime.UtcNow);
    }
}
