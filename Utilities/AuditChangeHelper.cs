using System.Text.Json;
using System.Text.Json.Serialization;

namespace AuditLogAPI.Utilities;

/// <summary>
/// Helper utility for creating and managing audit log changes data
/// </summary>
public static class AuditChangeHelper
{
    /// <summary>
    /// Represents a single field change
    /// </summary>
    public class FieldChange
    {
        [JsonPropertyName("field")]
        public string Field { get; set; } = string.Empty;

        [JsonPropertyName("oldValue")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public object? OldValue { get; set; }

        [JsonPropertyName("newValue")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public object? NewValue { get; set; }
    }

    /// <summary>
    /// Represents the complete changes object
    /// </summary>
    public class ChangesObject
    {
        [JsonPropertyName("changes")]
        public List<FieldChange> Changes { get; set; } = new();
    }

    /// <summary>
    /// Create a changes object for CREATE action
    /// </summary>
    public static string CreateForCreate(params (string field, object? value)[] changes)
    {
        var changesObj = new ChangesObject();
        foreach (var change in changes)
        {
            changesObj.Changes.Add(new FieldChange
            {
                Field = change.field,
                OldValue = null,
                NewValue = change.value
            });
        }
        return JsonSerializer.Serialize(changesObj, new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull });
    }

    /// <summary>
    /// Create a changes object for UPDATE action
    /// </summary>
    public static string CreateForUpdate(params (string field, object? oldValue, object? newValue)[] changes)
    {
        var changesObj = new ChangesObject();
        foreach (var change in changes)
        {
            changesObj.Changes.Add(new FieldChange
            {
                Field = change.field,
                OldValue = change.oldValue,
                NewValue = change.newValue
            });
        }
        return JsonSerializer.Serialize(changesObj, new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull });
    }

    /// <summary>
    /// Create a changes object for DELETE action
    /// </summary>
    public static string CreateForDelete(params (string field, object? value)[] changes)
    {
        var changesObj = new ChangesObject();
        foreach (var change in changes)
        {
            changesObj.Changes.Add(new FieldChange
            {
                Field = change.field,
                OldValue = change.value,
                NewValue = null
            });
        }
        return JsonSerializer.Serialize(changesObj, new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull });
    }

    /// <summary>
    /// Parse changes JSON string into ChangesObject
    /// </summary>
    public static ChangesObject? ParseChanges(string? changesJson)
    {
        if (string.IsNullOrEmpty(changesJson))
            return null;

        try
        {
            return JsonSerializer.Deserialize<ChangesObject>(changesJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to parse changes JSON: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Get the first field change from changes JSON
    /// </summary>
    public static FieldChange? GetFirstChange(string? changesJson)
    {
        var changes = ParseChanges(changesJson);
        return changes?.Changes.FirstOrDefault();
    }

    /// <summary>
    /// Add a field change to existing changes JSON
    /// </summary>
    public static string AddChange(string? existingChangesJson, string field, object? oldValue, object? newValue)
    {
        var changesObj = ParseChanges(existingChangesJson) ?? new ChangesObject();
        changesObj.Changes.Add(new FieldChange
        {
            Field = field,
            OldValue = oldValue,
            NewValue = newValue
        });
        return JsonSerializer.Serialize(changesObj, new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull });
    }
}
