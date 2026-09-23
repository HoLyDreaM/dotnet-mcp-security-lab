namespace McpSecurityLab.Server.Options;

/// <summary>
/// MCP sunucu kimlik bilgileri (appsettings: McpServer).
/// </summary>
public sealed class LabServerOptions
{
    public const string SectionName = "McpServer";

    public string Name { get; set; } = "mcp-security-lab";
    public string Version { get; set; } = "1.0.0";
}
