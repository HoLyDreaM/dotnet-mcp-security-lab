namespace McpSecurityLab.Server.Options;

public sealed class IdempotencyOptions
{
    public const string SectionName = "Idempotency";

    public bool InMemory { get; set; } = true;
}
