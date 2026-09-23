namespace McpSecurityLab.Server.Auth;

public sealed record CallerContext(
    string TenantId,
    string Subject,
    IReadOnlyList<string> Roles,
    string TraceId);
