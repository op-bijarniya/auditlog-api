using AuditLogAPI.Data;
using AuditLogAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AuditLogAPI.Services;

public class AuditLogService : IAuditLogService
{
    private readonly AuditLogContext _context;

    public AuditLogService(AuditLogContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<AuditLog>> GetAuditLogsAsync(AuditLogFilter filter)
    {
        var query = _context.AuditLogs.AsQueryable();

        // Apply filters
        if (!string.IsNullOrEmpty(filter.UserId))
        {
            query = query.Where(a => a.UserId == filter.UserId);
        }

        if (!string.IsNullOrEmpty(filter.Action))
        {
            query = query.Where(a => a.Action == filter.Action);
        }

        if (!string.IsNullOrEmpty(filter.EntityType))
        {
            query = query.Where(a => a.EntityType == filter.EntityType);
        }

        if (filter.StartDate.HasValue)
        {
            query = query.Where(a => a.CreatedAt >= filter.StartDate);
        }

        if (filter.EndDate.HasValue)
        {
            query = query.Where(a => a.CreatedAt <= filter.EndDate);
        }

        // Get total count before pagination
        var totalCount = await query.CountAsync();

        // Apply pagination
        var data = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<AuditLog>
        {
            Data = data,
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public async Task<AuditLog?> GetAuditLogByIdAsync(int id)
    {
        return await _context.AuditLogs.FindAsync(id);
    }

    public async Task<List<AuditLog>> GetAuditLogsByUserAsync(string userId)
    {
        return await _context.AuditLogs
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<AuditLog>> GetAuditLogsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.AuditLogs
            .Where(a => a.CreatedAt >= startDate && a.CreatedAt <= endDate)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }
}
