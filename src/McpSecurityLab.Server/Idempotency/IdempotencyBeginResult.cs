namespace McpSecurityLab.Server.Idempotency;

public enum IdempotencyBeginStatus
{
    Began,
    Replay,
    ConflictHash,
    InProgress
}

public sealed class IdempotencyBeginResult
{
    public required IdempotencyBeginStatus Status { get; init; }
    public string? ReplayPayload { get; init; }
}
