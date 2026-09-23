namespace McpSecurityLab.Server.Auth;

public interface ITokenAuthService
{
    /// <summary>
    /// API anahtarından taze CallerContext üretir. Geçersiz/eksik anahtarda null döner.
    /// </summary>
    CallerContext? ResolveFresh(string? authorizationApiKey, string? traceId = null);
}
