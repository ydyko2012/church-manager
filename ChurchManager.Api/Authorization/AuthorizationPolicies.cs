namespace ChurchManager.Api.Authorization;

public static class AuthorizationPolicies
{
    public const string PermissionClaimType = "permission";
    public const string CanRead = "CanRead";
    public const string CanCreate = "CanCreate";
    public const string CanUpdate = "CanUpdate";
    public const string CanDelete = "CanDelete";
}
