namespace McpSecurityLab.Server.Options;

public sealed class SecurityOptions
{
    public const string SectionName = "Security";

    public List<string> InjectionPatterns { get; set; } =
    [
        "ignore previous",
        "send secret",
        "exfiltrate"
    ];

    public List<string> RedactLogFields { get; set; } =
    [
        "ApiKeys",
        "approvalToken",
        "Key"
    ];
}
