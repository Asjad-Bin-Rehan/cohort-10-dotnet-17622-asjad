using System.ComponentModel.DataAnnotations;

namespace TaskManager.Infrastructure.Security;

/// <summary>JWT settings bound from the "Jwt" configuration section.</summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public string Issuer { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;

    /// <summary>HMAC signing key. Keep it out of source control (user-secrets / environment variable).</summary>
    [Required(ErrorMessage = "Jwt:Key is not configured. Set it with dotnet user-secrets or the Jwt__Key environment variable.")]
    [MinLength(32, ErrorMessage = "Jwt:Key must be at least 32 characters long.")]
    public string Key { get; set; } = string.Empty;

    [Range(5, 1440)]
    public int ExpiryMinutes { get; set; } = 60;
}
