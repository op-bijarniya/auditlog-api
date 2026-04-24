using AuditLogAPI.Models;

namespace AuditLogAPI.Services;

public interface IAuditLogService
{
    Task<PagedResult<AuditLog>> GetAuditLogsAsync(AuditLogFilter filter);
    Task<AuditLog?> GetAuditLogByIdAsync(int id);
    Task<List<AuditLog>> GetAuditLogsByUserAsync(string userId);
    Task<List<AuditLog>> GetAuditLogsByDateRangeAsync(DateTime startDate, DateTime endDate);
}
