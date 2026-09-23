using McpSecurityLab.Server.Auth;

namespace McpSecurityLab.Server.Audit;

public interface IAuditLogger
{
    void Log(
        string action,
        CallerContext? caller,
        bool success,
        string? detail = null,
        IReadOnlyDictionary<string, string>? fields = null);
}
