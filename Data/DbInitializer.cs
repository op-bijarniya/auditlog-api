using AuditLogAPI.Models;
using AuditLogAPI.Utilities;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AuditLogAPI.Data;

public static class DbInitializer
{
    public static void Initialize(AuditLogContext context)
    {
        // Create database if it doesn't exist
        context.Database.EnsureCreated();

        // Check if database already has data
        if (context.AuditLogs.Any())
        {
            return;
        }

        var auditLogs = GenerateTestData(1000);
        context.AuditLogs.AddRange(auditLogs);
        context.SaveChanges();
    }

    private static List<AuditLog> GenerateTestData(int recordCount)
    {
        var logs = new List<AuditLog>();
        var random = new Random(42); // Fixed seed for reproducibility

        // Sample data lists for variety
        var userIds = Enumerable.Range(1, 50).Select(i => $"user{i:D4}").ToList();
        userIds.AddRange(Enumerable.Range(1, 10).Select(i => $"admin{i:D3}"));
        userIds.Add("system");
        userIds.Add("service_account");

        var actions = new[] { "CREATE", "UPDATE", "DELETE", "VIEW", "EXPORT", "IMPORT", "DEPLOY", "CONFIGURE", "BACKUP", "RESTORE" };
        var entityTypes = new[] { "User", "Account", "Report", "Data", "Role", "Settings", "Document", "Project", "Team", "Configuration", "API_Key", "Integration", "Workflow", "Template" };
        var ipAddresses = GenerateIpAddresses(100, random);

        var baseDateTime = DateTime.UtcNow;

        for (int i = 0; i < recordCount; i++)
        {
            var userId = userIds[random.Next(userIds.Count)];
            var action = actions[random.Next(actions.Length)];
            var entityType = entityTypes[random.Next(entityTypes.Length)];
            var statusCode = GetRandomStatusCode(random);

            var changes = GenerateRandomChanges(entityType, action, random);
            var minutesAgo = random.Next(0, 43200); // Up to 30 days
            var createdAt = baseDateTime.AddMinutes(-minutesAgo);

            logs.Add(new AuditLog
            {
                UserId = userId,
                Action = action,
                EntityType = entityType,
                EntityId = $"{entityType.ToLower()}_{random.Next(1000, 9999999)}",
                Changes = changes,
                CreatedAt = createdAt,
                IpAddress = ipAddresses[random.Next(ipAddresses.Count)],
                StatusCode = statusCode
            });
        }

        return logs;
    }

    private static List<string> GenerateIpAddresses(int count, Random random)
    {
        var ips = new List<string>();
        var networks = new[] { "192.168", "10.0", "172.16", "203.0.113", "198.51.100", "192.0.2" };

        for (int i = 0; i < count; i++)
        {
            var network = networks[random.Next(networks.Length)];
            var octet3 = random.Next(0, 256);
            var octet4 = random.Next(0, 256);
            ips.Add($"{network}.{octet3}.{octet4}");
        }

        return ips;
    }

    private static int GetRandomStatusCode(Random random)
    {
        var statusCodes = new[] { 200, 201, 204, 400, 401, 403, 404, 500, 503 };
        var weights = new[] { 40, 25, 10, 10, 5, 3, 3, 3, 1 }; // Weighted distribution

        var totalWeight = weights.Sum();
        var randomValue = random.Next(totalWeight);
        var currentWeight = 0;

        for (int i = 0; i < statusCodes.Length; i++)
        {
            currentWeight += weights[i];
            if (randomValue < currentWeight)
            {
                return statusCodes[i];
            }
        }

        return statusCodes[0];
    }

    private static string GenerateRandomChanges(string entityType, string action, Random random)
    {
        return entityType switch
        {
            "User" => action switch
            {
                "CREATE" => AuditChangeHelper.CreateForCreate(
                    ("name", $"User_{random.Next(10000)}"),
                    ("email", $"user{random.Next(10000)}@example.com"),
                    ("department", "Engineering")
                ),
                "UPDATE" => AuditChangeHelper.CreateForUpdate(
                    ("email", $"old{random.Next(10000)}@example.com", $"updated{random.Next(10000)}@example.com"),
                    ("lastLogin", DateTime.UtcNow.AddDays(-random.Next(30)), DateTime.UtcNow)
                ),
                "DELETE" => AuditChangeHelper.CreateForDelete(
                    ("name", $"User_{random.Next(10000)}"),
                    ("email", $"user{random.Next(10000)}@example.com")
                ),
                _ => AuditChangeHelper.CreateForCreate(
                    ("viewType", "profile"),
                    ("duration", $"{random.Next(1, 300)} seconds")
                )
            },
            "Account" => action switch
            {
                "CREATE" => AuditChangeHelper.CreateForCreate(
                    ("accountType", "Premium"),
                    ("billingCycle", "monthly"),
                    ("amount", Math.Round(random.NextDouble() * 1000 + 50, 2))
                ),
                "UPDATE" => AuditChangeHelper.CreateForUpdate(
                    ("status", "Pending", "Active"),
                    ("billingCycle", "monthly", "annual")
                ),
                "DELETE" => AuditChangeHelper.CreateForDelete(
                    ("accountType", "Premium"),
                    ("status", "Active")
                ),
                _ => AuditChangeHelper.CreateForCreate(
                    ("viewDuration", $"{random.Next(60, 3600)} seconds")
                )
            },
            "Report" => action switch
            {
                "CREATE" => AuditChangeHelper.CreateForCreate(
                    ("title", $"Report_{random.Next(10000)}"),
                    ("template", "Standard"),
                    ("frequency", "Weekly")
                ),
                "UPDATE" => AuditChangeHelper.CreateForUpdate(
                    ("status", "Draft", "Published"),
                    ("version", random.Next(1, 5), random.Next(5, 10))
                ),
                "EXPORT" => AuditChangeHelper.CreateForCreate(
                    ("format", new[] { "PDF", "Excel", "CSV" }[random.Next(3)]),
                    ("recipientCount", random.Next(1, 50))
                ),
                _ => AuditChangeHelper.CreateForCreate(
                    ("duration", $"{random.Next(10, 600)} seconds")
                )
            },
            "Data" => action switch
            {
                "CREATE" => AuditChangeHelper.CreateForCreate(
                    ("dataset", $"Dataset_{random.Next(10000)}"),
                    ("sourceSystem", "Analytics"),
                    ("rowCount", random.Next(100, 1000000))
                ),
                "DELETE" => AuditChangeHelper.CreateForDelete(
                    ("dataset", $"Dataset_{random.Next(10000)}"),
                    ("status", "Active")
                ),
                "EXPORT" => AuditChangeHelper.CreateForCreate(
                    ("format", "Parquet"),
                    ("compressedSize", $"{random.Next(100, 10000)} MB"),
                    ("destination", "S3")
                ),
                _ => AuditChangeHelper.CreateForCreate(
                    ("recordsProcessed", random.Next(1000, 100000))
                )
            },
            "Role" => action switch
            {
                "CREATE" => AuditChangeHelper.CreateForCreate(
                    ("roleName", $"Role_{random.Next(10000)}"),
                    ("permissions", "read,write,delete"),
                    ("scope", "Organization")
                ),
                "UPDATE" => AuditChangeHelper.CreateForUpdate(
                    ("permissions", "read,write,delete", "read,execute"),
                    ("scope", "Organization", "Department")
                ),
                _ => AuditChangeHelper.CreateForCreate(
                    ("membersCount", random.Next(1, 100))
                )
            },
            "Settings" => action switch
            {
                "CREATE" => AuditChangeHelper.CreateForCreate(
                    ("category", new[] { "Security", "Notification", "Display", "Integration" }[random.Next(4)]),
                    ("theme", new[] { "Light", "Dark" }[random.Next(2)])
                ),
                "UPDATE" => AuditChangeHelper.CreateForUpdate(
                    ("category", "Display", "Security"),
                    ("theme", "Light", "Dark"),
                    ("fontSize", "Medium", "Large"),
                    ("notificationsEnabled", true, false)
                ),
                _ => AuditChangeHelper.CreateForCreate(
                    ("configKey", $"CONFIG_{random.Next(10000)}")
                )
            },
            "Document" => action switch
            {
                "CREATE" => AuditChangeHelper.CreateForCreate(
                    ("title", $"Doc_{random.Next(10000)}"),
                    ("type", "PDF"),
                    ("size", $"{random.Next(100, 50000)} KB")
                ),
                "UPDATE" => AuditChangeHelper.CreateForUpdate(
                    ("status", "Draft", "Published"),
                    ("version", random.Next(1, 10), random.Next(10, 20))
                ),
                _ => AuditChangeHelper.CreateForCreate(
                    ("accessLevel", new[] { "Public", "Private", "Restricted" }[random.Next(3)])
                )
            },
            "Project" => action switch
            {
                "CREATE" => AuditChangeHelper.CreateForCreate(
                    ("projectName", $"Project_{random.Next(10000)}"),
                    ("team", $"Team_{random.Next(100)}"),
                    ("status", "Active")
                ),
                "UPDATE" => AuditChangeHelper.CreateForUpdate(
                    ("progress", random.Next(0, 50), random.Next(50, 101)),
                    ("budget", Math.Round(random.NextDouble() * 500000 + 10000, 2), Math.Round(random.NextDouble() * 500000 + 10000, 2))
                ),
                _ => AuditChangeHelper.CreateForCreate(
                    ("milestone", $"Milestone_{random.Next(100)}")
                )
            },
            "Team" => action switch
            {
                "CREATE" => AuditChangeHelper.CreateForCreate(
                    ("teamName", $"Team_{random.Next(10000)}"),
                    ("manager", $"Manager_{random.Next(1000)}"),
                    ("size", random.Next(2, 50))
                ),
                "UPDATE" => AuditChangeHelper.CreateForUpdate(
                    ("members", random.Next(2, 25), random.Next(25, 50)),
                    ("budget", Math.Round(random.NextDouble() * 1000000 + 50000, 2), Math.Round(random.NextDouble() * 1000000 + 50000, 2))
                ),
                _ => AuditChangeHelper.CreateForCreate(
                    ("projects", random.Next(1, 20))
                )
            },
            "Configuration" => action switch
            {
                "CREATE" => AuditChangeHelper.CreateForCreate(
                    ("configKey", $"CONFIG_{random.Next(10000)}"),
                    ("environment", new[] { "Dev", "Test", "Prod" }[random.Next(3)]),
                    ("value", "initial_value")
                ),
                "UPDATE" => AuditChangeHelper.CreateForUpdate(
                    ("configKey", $"CONFIG_{random.Next(10000)}", $"CONFIG_{random.Next(10000)}"),
                    ("value", $"Value_{random.Next(1000)}", $"Value_{random.Next(1000)}")
                ),
                _ => AuditChangeHelper.CreateForCreate(
                    ("environment", new[] { "Dev", "Test", "Prod" }[random.Next(3)])
                )
            },
            "API_Key" => action switch
            {
                "CREATE" => AuditChangeHelper.CreateForCreate(
                    ("scope", "read:write"),
                    ("expiresIn", "90 days")
                ),
                "DELETE" => AuditChangeHelper.CreateForDelete(
                    ("scope", "read:write"),
                    ("reason", "Key rotation")
                ),
                _ => AuditChangeHelper.CreateForCreate(
                    ("usageCount", random.Next(0, 100000))
                )
            },
            _ => AuditChangeHelper.CreateForCreate(
                ("action", action),
                ("entityId", random.Next(10000)),
                ("timestamp", DateTime.UtcNow.ToString("O"))
            )
        };
    }
}
