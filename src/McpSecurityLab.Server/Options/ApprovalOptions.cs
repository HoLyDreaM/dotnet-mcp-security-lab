namespace McpSecurityLab.Server.Options;

public sealed class ApprovalOptions
{
    public const string SectionName = "Approval";

    public List<string> ValidTokens { get; set; } = [];
}
