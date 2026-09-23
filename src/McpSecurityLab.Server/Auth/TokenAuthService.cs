using Microsoft.Extensions.Options;
using McpSecurityLab.Server.Options;

namespace McpSecurityLab.Server.Auth;

public sealed class TokenAuthService : ITokenAuthService
{
    private readonly AuthOptions _options;

    public TokenAuthService(IOptions<AuthOptions> options)
    {
        _options = options.Value;
    }

    public CallerContext? ResolveFresh(string? authorizationApiKey, string? traceId = null)
    {
        if (string.IsNullOrWhiteSpace(authorizationApiKey))
        {
            return null;
        }

        var entry = _options.ApiKeys.FirstOrDefault(k =>
            string.Equals(k.Key, authorizationApiKey.Trim(), StringComparison.Ordinal));

        if (entry is null)
        {
            return null;
        }

        return new CallerContext(
            TenantId: entry.TenantId,
            Subject: entry.Subject,
            Roles: entry.Roles.ToArray(),
            TraceId: string.IsNullOrWhiteSpace(traceId) ? Guid.NewGuid().ToString("N") : traceId);
    }
}
