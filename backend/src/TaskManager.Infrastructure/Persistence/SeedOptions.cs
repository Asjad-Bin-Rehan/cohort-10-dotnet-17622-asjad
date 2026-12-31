namespace TaskManager.Infrastructure.Persistence;

/// <summary>Optional initial admin account, bound from the "Seed" configuration section.</summary>
public sealed class SeedOptions
{
    public const string SectionName = "Seed";

    public string? AdminEmail { get; set; }

    public string? AdminPassword { get; set; }

    public string AdminFullName { get; set; } = "Administrator";
}
