using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using McpSecurityLab.Server.Approval;
using McpSecurityLab.Server.Audit;
using McpSecurityLab.Server.Auth;
using McpSecurityLab.Server.Idempotency;
using McpSecurityLab.Server.Options;
using McpSecurityLab.Server.Policy;
using McpSecurityLab.Server.Services;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

var builder = Host.CreateApplicationBuilder(args);

builder.Logging.AddConsole(options =>
{
    // MCP JSON-RPC stdout kullanır; tüm loglar stderr'e gider.
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

// Önce örnek şablon, sonra yerel appsettings.json (gitignore) — yerel değerler üstün gelir.
builder.Configuration
    .AddJsonFile("appsettings.example.json", optional: true, reloadOnChange: false)
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false);

builder.Services.Configure<LabServerOptions>(builder.Configuration.GetSection(LabServerOptions.SectionName));
builder.Services.Configure<AuthOptions>(builder.Configuration.GetSection(AuthOptions.SectionName));
builder.Services.Configure<ApprovalOptions>(builder.Configuration.GetSection(ApprovalOptions.SectionName));
builder.Services.Configure<IdempotencyOptions>(builder.Configuration.GetSection(IdempotencyOptions.SectionName));
builder.Services.Configure<SecurityOptions>(builder.Configuration.GetSection(SecurityOptions.SectionName));

builder.Services.AddSingleton<ICallerContextAccessor, CallerContextAccessor>();
builder.Services.AddSingleton<ITokenAuthService, TokenAuthService>();
builder.Services.AddSingleton<IToolAuthorizationPolicy, ToolAuthorizationPolicy>();
builder.Services.AddSingleton<IPromptInjectionGuard, PromptInjectionGuard>();
builder.Services.AddSingleton<IApprovalService, ApprovalService>();
builder.Services.AddSingleton<IIdempotencyService, InMemoryIdempotencyService>();
builder.Services.AddSingleton<IAuditLogger, AuditLogger>();
builder.Services.AddSingleton<IDocumentStore, InMemoryDocumentStore>();
builder.Services.AddSingleton<IDocumentWorkspaceAppService, DocumentWorkspaceAppService>();

var mcpSettings = new LabServerOptions();
builder.Configuration.GetSection(LabServerOptions.SectionName).Bind(mcpSettings);

builder.Services
    .AddMcpServer(options =>
    {
        options.ServerInfo = new Implementation
        {
            Name = mcpSettings.Name,
            Version = mcpSettings.Version
        };
    })
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();
