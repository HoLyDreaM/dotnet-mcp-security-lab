using Microsoft.Extensions.Options;
using McpSecurityLab.Server.Options;

namespace McpSecurityLab.Server.Policy;

public sealed class PromptInjectionGuard : IPromptInjectionGuard
{
    private readonly IReadOnlyList<string> _patterns;

    public PromptInjectionGuard(IOptions<SecurityOptions> options)
    {
        _patterns = options.Value.InjectionPatterns
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Select(p => p.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public InjectionScanResult Scan(string? externalText)
    {
        if (string.IsNullOrWhiteSpace(externalText))
        {
            return InjectionScanResult.Allow;
        }

        var text = externalText.ToLowerInvariant();
        foreach (var pattern in _patterns)
        {
            if (text.Contains(pattern.ToLowerInvariant(), StringComparison.Ordinal))
            {
                // Eğitim senaryosu: eşleşme → Deny; agresif/çoklu eşleşme Escalation örneği.
                var hitCount = _patterns.Count(p =>
                    text.Contains(p.ToLowerInvariant(), StringComparison.Ordinal));
                return hitCount >= 2 ? InjectionScanResult.Escalate : InjectionScanResult.Deny;
            }
        }

        return InjectionScanResult.Allow;
    }
}
