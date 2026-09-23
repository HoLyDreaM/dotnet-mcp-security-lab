namespace McpSecurityLab.Server.Options;

public sealed class SecurityOptions
{
    public const string SectionName = "Security";

    public List<string> InjectionPatterns { get; set; } = [];

    public List<string> RedactLogFields { get; set; } = [];
}
