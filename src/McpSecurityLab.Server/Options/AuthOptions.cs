namespace McpSecurityLab.Server.Options;

public sealed class AuthOptions
{
    public const string SectionName = "Auth";

    public List<ApiKeyEntry> ApiKeys { get; set; } = [];
}

public sealed class ApiKeyEntry
{
    public string Key { get; set; } = string.Empty;
    public string TenantId { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = [];
}
