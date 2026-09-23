using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using McpSecurityLab.Server.Auth;
using McpSecurityLab.Server.Options;

namespace McpSecurityLab.Server.Audit;

public sealed class AuditLogger : IAuditLogger
{
    private readonly ILogger<AuditLogger> _logger;
    private readonly SecurityOptions _security;
    private readonly AuthOptions _auth;

    public AuditLogger(
        ILogger<AuditLogger> logger,
        IOptions<SecurityOptions> security,
        IOptions<AuthOptions> auth)
    {
        _logger = logger;
        _security = security.Value;
        _auth = auth.Value;
    }

    public void Log(
        string action,
        CallerContext? caller,
        bool success,
        string? detail = null,
        IReadOnlyDictionary<string, string>? fields = null)
    {
        var safeDetail = RedactText(detail);
        var safeFields = fields is null
            ? null
            : fields.ToDictionary(
                kv => kv.Key,
                kv => IsRedactedFieldName(kv.Key)
                    ? "[REDACTED]"
                    : (RedactText(kv.Value) ?? string.Empty),
                StringComparer.OrdinalIgnoreCase);

        _logger.LogInformation(
            "Audit action={Action} success={Success} tenant={Tenant} subject={Subject} trace={Trace} detail={Detail} fields={Fields}",
            action,
            success,
            caller?.TenantId ?? "-",
            caller?.Subject ?? "-",
            caller?.TraceId ?? "-",
            safeDetail ?? "-",
            safeFields is null ? "-" : string.Join(";", safeFields.Select(kv => $"{kv.Key}={kv.Value}")));
    }

    private bool IsRedactedFieldName(string fieldName) =>
        _security.RedactLogFields.Any(f =>
            !string.IsNullOrWhiteSpace(f)
            && string.Equals(f.Trim(), fieldName, StringComparison.OrdinalIgnoreCase));

    private string? RedactText(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }

        var result = value;
        foreach (var key in _auth.ApiKeys.Select(k => k.Key).Where(k => !string.IsNullOrWhiteSpace(k)))
        {
            result = result.Replace(key, "[REDACTED]", StringComparison.Ordinal);
        }

        foreach (var fieldHint in _security.RedactLogFields)
        {
            if (string.IsNullOrWhiteSpace(fieldHint))
            {
                continue;
            }

            // Serbest metinde approvalToken=xxx / "Key":"xxx" kalıpları
            result = Regex.Replace(
                result,
                $@"(?i)({Regex.Escape(fieldHint)}\s*[=:]\s*)([^\s,;}}]+)",
                "$1[REDACTED]");
        }

        return result;
    }
}
