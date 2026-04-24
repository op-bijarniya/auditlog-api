# Audit Logs System - Implementation Guide

## Overview
This audit logging system tracks changes to entities with detailed field-level change tracking. It captures what changed, the previous value, and the current value for CREATE, UPDATE, and DELETE operations.

## JSON Structure

### Format
```json
{
  "changes": [
    {
      "field": "fieldName",
      "oldValue": "previousValue",
      "newValue": "currentValue"
    },
    {
      "field": "anotherField",
      "oldValue": "oldValue",
      "newValue": "newValue"
    }
  ]
}
```

## Action-Specific Examples

### CREATE Action
When creating a new record, the `oldValue` should be `null`:
```json
{
  "changes": [
    {
      "field": "category",
      "oldValue": null,
      "newValue": "Security"
    },
    {
      "field": "theme",
      "oldValue": null,
      "newValue": "Dark"
    }
  ]
}
```

### UPDATE Action
When updating a record, both `oldValue` and `newValue` should be present:
```json
{
  "changes": [
    {
      "field": "category",
      "oldValue": "Display",
      "newValue": "Security"
    },
    {
      "field": "theme",
      "oldValue": "Light",
      "newValue": "Dark"
    }
  ]
}
```

### DELETE Action
When deleting a record, the `newValue` should be `null`:
```json
{
  "changes": [
    {
      "field": "category",
      "oldValue": "Security",
      "newValue": null
    },
    {
      "field": "theme",
      "oldValue": "Dark",
      "newValue": null
    }
  ]
}
```

## Backend Usage

### Using the AuditChangeHelper Utility

The `AuditChangeHelper` utility class provides convenient methods for creating properly formatted audit log changes:

#### CREATE Action Example
```csharp
using AuditLogAPI.Utilities;

var changes = AuditChangeHelper.CreateForCreate(
    ("category", "Security"),
    ("theme", "Dark"),
    ("fontSize", "Large")
);

var auditLog = new AuditLog
{
    UserId = "user123",
    Action = "CREATE",
    EntityType = "Settings",
    EntityId = "settings456",
    Changes = changes,
    CreatedAt = DateTime.UtcNow,
    IpAddress = "192.168.1.1",
    StatusCode = 201
};

await _auditLogService.CreateAuditLogAsync(auditLog);
```

#### UPDATE Action Example
```csharp
var changes = AuditChangeHelper.CreateForUpdate(
    ("category", "Display", "Security"),
    ("theme", "Light", "Dark"),
    ("fontSize", "Medium", "Large")
);

var auditLog = new AuditLog
{
    UserId = "user123",
    Action = "UPDATE",
    EntityType = "Settings",
    EntityId = "settings456",
    Changes = changes,
    CreatedAt = DateTime.UtcNow,
    IpAddress = "192.168.1.1",
    StatusCode = 200
};

await _auditLogService.CreateAuditLogAsync(auditLog);
```

#### DELETE Action Example
```csharp
var changes = AuditChangeHelper.CreateForDelete(
    ("category", "Security"),
    ("theme", "Dark")
);

var auditLog = new AuditLog
{
    UserId = "user123",
    Action = "DELETE",
    EntityType = "Settings",
    EntityId = "settings456",
    Changes = changes,
    CreatedAt = DateTime.UtcNow,
    IpAddress = "192.168.1.1",
    StatusCode = 200
};

await _auditLogService.CreateAuditLogAsync(auditLog);
```

### Parsing Existing Changes

```csharp
// Parse changes JSON
var changesObj = AuditChangeHelper.ParseChanges(auditLog.Changes);
foreach (var change in changesObj.Changes)
{
    Console.WriteLine($"Field: {change.Field}");
    Console.WriteLine($"Old: {change.OldValue}");
    Console.WriteLine($"New: {change.NewValue}");
}

// Get first change
var firstChange = AuditChangeHelper.GetFirstChange(auditLog.Changes);

// Add change to existing changes
var updatedChanges = AuditChangeHelper.AddChange(
    existingChanges: auditLog.Changes,
    field: "newField",
    oldValue: "oldVal",
    newValue: "newVal"
);
```

## Frontend Display

### Table Columns
The audit logs are displayed in a table with the following columns:
- **ID**: Unique identifier
- **User ID**: User who made the change
- **Action**: CREATE, UPDATE, DELETE, VIEW, or EXPORT
- **Entity Type**: Type of entity changed
- **Entity ID**: ID of the entity
- **Field Name**: Name of the first changed field
- **Previous Value**: Old value (for UPDATE), N/A for CREATE, deleted value for DELETE
- **Current Value**: New value (for UPDATE), newly created value for CREATE, N/A for DELETE
- **Date/Time**: When the change occurred
- **Status Code**: HTTP response status

### Detail Modal
Clicking on a row opens a detailed view showing:
1. All audit log metadata (ID, User ID, Action, Entity Type, etc.)
2. **Field Changes Table**: Shows all changed fields with their old and new values
3. **Raw Changes JSON**: Shows the complete JSON structure for advanced inspection

### Display Logic by Action Type

**CREATE Action**
- Previous Value: Shows "N/A" (grayed out)
- Current Value: Shows the newly created value

**UPDATE Action**
- Previous Value: Shows the old value (red background)
- Current Value: Shows the new value (green background)

**DELETE Action**
- Previous Value: Shows the deleted value
- Current Value: Shows "N/A" (grayed out)

## Architecture

### Database Schema
The `AuditLog` table has the following structure:
- `Id` (int, primary key)
- `UserId` (string, nullable)
- `Action` (string) - CREATE, UPDATE, DELETE, VIEW, EXPORT
- `EntityType` (string)
- `EntityId` (string)
- `Changes` (string) - JSON format changes
- `CreatedAt` (datetime)
- `IpAddress` (string, nullable)
- `StatusCode` (int, nullable)

### Frontend Components
- **AuditLogsViewer.jsx**: Main component managing the audit logs display
- **GenericTable.jsx**: Reusable table component with sorting and pagination
- **Styling**: CSS modules for consistent theming

## Best Practices

1. **Always provide field names in lowercase or camelCase** for consistency
2. **Include relevant fields only** - don't log unchanged fields
3. **Use consistent field names** across your application
4. **Include status codes** to track request success/failure
5. **Capture IP addresses** where applicable for security audits
6. **Use proper action names**: CREATE, UPDATE, DELETE, VIEW, EXPORT
7. **Log boolean values properly** - JSON will handle true/false automatically
8. **Consider sensitive data** - don't log passwords or tokens; use masked values instead

## Supported Data Types

The system handles the following data types in changes:
- `string`: Text values
- `number`: Integers and decimals
- `boolean`: true/false values
- `null`: For CREATE (oldValue) and DELETE (newValue)
- `Date`: Will be converted to string representation
- `object`: Complex objects will be JSON stringified

## Limitations

- The modal can display multiple field changes (not limited to one)
- Table columns show only the first field change for space efficiency
- Maximum field length for display: 150px with tooltip overflow
- JSON parsing errors are caught and displayed gracefully
