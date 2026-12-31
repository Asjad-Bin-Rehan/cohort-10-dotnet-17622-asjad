using TaskManager.Domain.Enums;

namespace TaskManager.Application.Common;

/// <summary>The authenticated user making the current request.</summary>
public sealed record CurrentUser(Guid Id, UserRole Role)
{
    public bool IsAdmin => Role == UserRole.Admin;
}
