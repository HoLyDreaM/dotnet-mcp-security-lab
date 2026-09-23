namespace McpSecurityLab.Server.Domain;

public sealed class Document
{
    public required string Id { get; init; }
    public required string TenantId { get; init; }
    public required string Title { get; init; }
    public required string Summary { get; init; }
    public required string Status { get; set; }
    public string? BodyPreview { get; init; }
}
