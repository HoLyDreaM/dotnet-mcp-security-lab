namespace McpSecurityLab.Server.Idempotency;

public interface IIdempotencyService
{
    string ComputeRequestHash(string canonicalPayload);
    IdempotencyBeginResult Begin(string idempotencyKey, string requestHash);
    void Complete(string idempotencyKey, string resultPayload);
    void Fail(string idempotencyKey);
}
