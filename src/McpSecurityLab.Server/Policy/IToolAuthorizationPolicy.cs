using McpSecurityLab.Server.Auth;

namespace McpSecurityLab.Server.Policy;

public enum ToolPermission
{
    Read,
    Write,
    Notify
}

public interface IToolAuthorizationPolicy
{
    bool IsAuthorized(CallerContext caller, ToolPermission permission);
    bool HasRole(CallerContext caller, string role);
}
