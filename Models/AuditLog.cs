namespace AuditLogAPI.Models;

/// <summary>
/// Represents an audit log entry for tracking entity changes
/// </summary>
public class AuditLog
{
    public int Id { get; set; }
    public string? UserId { get; set; }
    public string? Action { get; set; }
    public string? EntityType { get; set; }
    public string? EntityId { get; set; }
    
    /// <summary>
    /// Changes data stored as JSON string in the following format:
    /// 
    /// For UPDATE actions:
    /// {
    ///   "changes": [
    ///     {
    ///       "field": "fieldName",
    ///       "oldValue": "previousValue",
    ///       "newValue": "currentValue"
    ///     },
    ///     {
    ///       "field": "anotherField",
    ///       "oldValue": "oldData",
    ///       "newValue": "newData"
    ///     }
    ///   ]
    /// }
    /// 
    /// For CREATE actions:
    /// {
    ///   "changes": [
    ///     {
    ///       "field": "fieldName",
    ///       "oldValue": null,
    ///       "newValue": "initialValue"
    ///     }
    ///   ]
    /// }
    /// 
    /// For DELETE actions:
    /// {
    ///   "changes": [
    ///     {
    ///       "field": "fieldName",
    ///       "oldValue": "valueBeforeDelete",
    ///       "newValue": null
    ///     }
    ///   ]
    /// }
    /// </summary>
    public string? Changes { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public string? IpAddress { get; set; }
    public int? StatusCode { get; set; }
}
