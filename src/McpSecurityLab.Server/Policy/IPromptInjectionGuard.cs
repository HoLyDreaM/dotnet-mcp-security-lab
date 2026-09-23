namespace McpSecurityLab.Server.Policy;

public enum InjectionScanResult
{
    Allow,
    Deny,
    Escalate
}

public interface IPromptInjectionGuard
{
    InjectionScanResult Scan(string? externalText);
}
