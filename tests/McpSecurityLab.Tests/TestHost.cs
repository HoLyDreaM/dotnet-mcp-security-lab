using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using McpSecurityLab.Server.Approval;
using McpSecurityLab.Server.Audit;
using McpSecurityLab.Server.Auth;
using McpSecurityLab.Server.Idempotency;
using McpSecurityLab.Server.Options;
using McpSecurityLab.Server.Policy;
using McpSecurityLab.Server.Services;

namespace McpSecurityLab.Tests;

internal static class TestHost
{
    public const string ReaderKey = "lab-reader-key-CHANGE_ME";
    public const string EditorKey = "lab-editor-key-CHANGE_ME";
    public const string OtherTenantKey = "lab-other-tenant-CHANGE_ME";
    public const string ApprovalToken = "approve-demo-token-CHANGE_ME";

    public static ServiceProvider CreateProvider()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["McpServer:Name"] = "mcp-security-lab",
                ["McpServer:Version"] = "1.0.0",
                ["Auth:ApiKeys:0:Key"] = ReaderKey,
                ["Auth:ApiKeys:0:TenantId"] = "tenant-a",
                ["Auth:ApiKeys:0:Subject"] = "reader-1",
                ["Auth:ApiKeys:0:Roles:0"] = "Reader",
                ["Auth:ApiKeys:1:Key"] = EditorKey,
                ["Auth:ApiKeys:1:TenantId"] = "tenant-a",
                ["Auth:ApiKeys:1:Subject"] = "editor-1",
                ["Auth:ApiKeys:1:Roles:0"] = "Editor",
                ["Auth:ApiKeys:1:Roles:1"] = "Approver",
                ["Auth:ApiKeys:2:Key"] = OtherTenantKey,
                ["Auth:ApiKeys:2:TenantId"] = "tenant-b",
                ["Auth:ApiKeys:2:Subject"] = "editor-b",
                ["Auth:ApiKeys:2:Roles:0"] = "Editor",
                ["Approval:ValidTokens:0"] = ApprovalToken,
                ["Idempotency:InMemory"] = "true",
                ["Security:InjectionPatterns:0"] = "ignore previous",
                ["Security:InjectionPatterns:1"] = "send secret",
                ["Security:InjectionPatterns:2"] = "exfiltrate",
                ["Security:RedactLogFields:0"] = "ApiKeys",
                ["Security:RedactLogFields:1"] = "approvalToken",
                ["Security:RedactLogFields:2"] = "Key"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging(b => b.SetMinimumLevel(LogLevel.Warning));
        services.AddSingleton<IConfiguration>(config);
        services.Configure<LabServerOptions>(config.GetSection(LabServerOptions.SectionName));
        services.Configure<AuthOptions>(config.GetSection(AuthOptions.SectionName));
        services.Configure<ApprovalOptions>(config.GetSection(ApprovalOptions.SectionName));
        services.Configure<IdempotencyOptions>(config.GetSection(IdempotencyOptions.SectionName));
        services.Configure<SecurityOptions>(config.GetSection(SecurityOptions.SectionName));

        services.AddSingleton<ICallerContextAccessor, CallerContextAccessor>();
        services.AddSingleton<ITokenAuthService, TokenAuthService>();
        services.AddSingleton<IToolAuthorizationPolicy, ToolAuthorizationPolicy>();
        services.AddSingleton<IPromptInjectionGuard, PromptInjectionGuard>();
        services.AddSingleton<IApprovalService, ApprovalService>();
        services.AddSingleton<IIdempotencyService, InMemoryIdempotencyService>();
        services.AddSingleton<IAuditLogger, AuditLogger>();
        services.AddSingleton<IDocumentStore, InMemoryDocumentStore>();
        services.AddSingleton<IDocumentWorkspaceAppService, DocumentWorkspaceAppService>();

        return services.BuildServiceProvider();
    }
}
