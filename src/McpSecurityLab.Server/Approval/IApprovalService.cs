namespace McpSecurityLab.Server.Approval;

public interface IApprovalService
{
    bool Validate(string? approvalToken);
}
