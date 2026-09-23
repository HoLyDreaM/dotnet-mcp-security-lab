using McpSecurityLab.Server.Auth;

namespace McpSecurityLab.Server.Policy;

public sealed class ToolAuthorizationPolicy : IToolAuthorizationPolicy
{
    public const string RoleReader = "Reader";
    public const string RoleEditor = "Editor";
    public const string RoleApprover = "Approver";

    public bool HasRole(CallerContext caller, string role) =>
        caller.Roles.Any(r => string.Equals(r, role, StringComparison.OrdinalIgnoreCase));

    public bool IsAuthorized(CallerContext caller, ToolPermission permission)
    {
        return permission switch
        {
            ToolPermission.Read =>
                HasRole(caller, RoleReader) || HasRole(caller, RoleEditor) || HasRole(caller, RoleApprover),
            ToolPermission.Write =>
                HasRole(caller, RoleEditor) || HasRole(caller, RoleApprover),
            ToolPermission.Notify =>
                HasRole(caller, RoleEditor) || HasRole(caller, RoleApprover),
            _ => false
        };
    }
}
