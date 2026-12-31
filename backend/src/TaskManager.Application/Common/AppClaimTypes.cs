namespace TaskManager.Application.Common;

/// <summary>Claim names used in the JWT access token.</summary>
public static class AppClaimTypes
{
    public const string UserId = "sub";
    public const string Email = "email";
    public const string Name = "name";
    public const string Role = "role";
}
