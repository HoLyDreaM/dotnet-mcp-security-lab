using Microsoft.Extensions.Options;
using McpSecurityLab.Server.Options;

namespace McpSecurityLab.Server.Approval;

public sealed class ApprovalService : IApprovalService
{
    private readonly ApprovalOptions _options;

    public ApprovalService(IOptions<ApprovalOptions> options)
    {
        _options = options.Value;
    }

    public bool Validate(string? approvalToken)
    {
        if (string.IsNullOrWhiteSpace(approvalToken))
        {
            return false;
        }

        return _options.ValidTokens.Any(t =>
            string.Equals(t, approvalToken.Trim(), StringComparison.Ordinal));
    }
}
