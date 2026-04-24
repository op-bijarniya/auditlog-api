using AuditLogAPI.Models;
using AuditLogAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace AuditLogAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuditLogsController : ControllerBase
{
    private readonly IAuditLogService _auditLogService;
    private readonly ILogger<AuditLogsController> _logger;

    public AuditLogsController(IAuditLogService auditLogService, ILogger<AuditLogsController> logger)
    {
        _auditLogService = auditLogService;
        _logger = logger;
    }

    /// <summary>
    /// Get paginated audit logs with filtering options
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<AuditLog>>> GetAuditLogs(
        [FromQuery] string? userId,
        [FromQuery] string? action,
        [FromQuery] string? entityType,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var filter = new AuditLogFilter
            {
                UserId = userId,
                Action = action,
                EntityType = entityType,
                StartDate = startDate,
                EndDate = endDate,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            var result = await _auditLogService.GetAuditLogsAsync(filter);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving audit logs");
            return BadRequest("An error occurred while retrieving audit logs");
        }
    }

    /// <summary>
    /// Get audit log by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<AuditLog>> GetAuditLogById(int id)
    {
        try
        {
            var auditLog = await _auditLogService.GetAuditLogByIdAsync(id);
            if (auditLog == null)
            {
                return NotFound();
            }

            return Ok(auditLog);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving audit log with id {Id}", id);
            return BadRequest("An error occurred while retrieving the audit log");
        }
    }

    /// <summary>
    /// Get all audit logs for a specific user
    /// </summary>
    [HttpGet("user/{userId}")]
    public async Task<ActionResult<List<AuditLog>>> GetAuditLogsByUser(string userId)
    {
        try
        {
            var auditLogs = await _auditLogService.GetAuditLogsByUserAsync(userId);
            return Ok(auditLogs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving audit logs for user {UserId}", userId);
            return BadRequest("An error occurred while retrieving audit logs");
        }
    }

    /// <summary>
    /// Get audit logs within a date range
    /// </summary>
    [HttpGet("date-range")]
    public async Task<ActionResult<List<AuditLog>>> GetAuditLogsByDateRange(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        try
        {
            var auditLogs = await _auditLogService.GetAuditLogsByDateRangeAsync(startDate, endDate);
            return Ok(auditLogs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving audit logs for date range");
            return BadRequest("An error occurred while retrieving audit logs");
        }
    }
}
