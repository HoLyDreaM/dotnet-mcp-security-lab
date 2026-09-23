using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;

namespace McpSecurityLab.Server.Idempotency;

public sealed class InMemoryIdempotencyService : IIdempotencyService
{
    private enum EntryState
    {
        InProgress,
        Completed,
        Failed
    }

    private sealed class Entry
    {
        public required string RequestHash { get; init; }
        public EntryState State { get; set; }
        public string? ResultPayload { get; set; }
    }

    private readonly ConcurrentDictionary<string, Entry> _store = new(StringComparer.Ordinal);

    public string ComputeRequestHash(string canonicalPayload)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(canonicalPayload));
        return Convert.ToHexString(bytes);
    }

    public IdempotencyBeginResult Begin(string idempotencyKey, string requestHash)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            throw new ArgumentException("Idempotency key zorunludur.", nameof(idempotencyKey));
        }

        while (true)
        {
            if (_store.TryGetValue(idempotencyKey, out var existing))
            {
                if (!string.Equals(existing.RequestHash, requestHash, StringComparison.OrdinalIgnoreCase))
                {
                    return new IdempotencyBeginResult { Status = IdempotencyBeginStatus.ConflictHash };
                }

                return existing.State switch
                {
                    EntryState.Completed => new IdempotencyBeginResult
                    {
                        Status = IdempotencyBeginStatus.Replay,
                        ReplayPayload = existing.ResultPayload
                    },
                    EntryState.InProgress => new IdempotencyBeginResult
                    {
                        Status = IdempotencyBeginStatus.InProgress
                    },
                    EntryState.Failed => TryReclaimFailed(idempotencyKey, requestHash, existing),
                    _ => new IdempotencyBeginResult { Status = IdempotencyBeginStatus.InProgress }
                };
            }

            var created = new Entry
            {
                RequestHash = requestHash,
                State = EntryState.InProgress
            };

            if (_store.TryAdd(idempotencyKey, created))
            {
                return new IdempotencyBeginResult { Status = IdempotencyBeginStatus.Began };
            }
        }
    }

    private IdempotencyBeginResult TryReclaimFailed(string key, string requestHash, Entry existing)
    {
        var replacement = new Entry
        {
            RequestHash = requestHash,
            State = EntryState.InProgress
        };

        if (_store.TryUpdate(key, replacement, existing))
        {
            return new IdempotencyBeginResult { Status = IdempotencyBeginStatus.Began };
        }

        return Begin(key, requestHash);
    }

    public void Complete(string idempotencyKey, string resultPayload)
    {
        if (!_store.TryGetValue(idempotencyKey, out var entry))
        {
            return;
        }

        entry.State = EntryState.Completed;
        entry.ResultPayload = resultPayload;
    }

    public void Fail(string idempotencyKey)
    {
        if (!_store.TryGetValue(idempotencyKey, out var entry))
        {
            return;
        }

        entry.State = EntryState.Failed;
        entry.ResultPayload = null;
    }
}
