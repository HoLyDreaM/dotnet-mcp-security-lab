namespace McpSecurityLab.Server.Dtos;

public sealed class DocumentSummaryDto
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public required string Summary { get; init; }
    public required string Status { get; init; }
}

public sealed class DocumentSearchHitDto
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public required string Status { get; init; }
}

public sealed record UpdateStatusResultDto
{
    public required string DocumentId { get; init; }
    public required string Status { get; init; }
    public required bool Replayed { get; init; }
}

public sealed class NotifyResultDto
{
    public required string Outcome { get; init; }
    public required string Message { get; init; }
}

public sealed class ToolErrorDto
{
    public required string Code { get; init; }
    public required string Message { get; init; }
}
