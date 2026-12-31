using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Common;
using TaskManager.Domain.Enums;

namespace TaskManager.Tests.Api;

public static class ControllerTestHelpers
{
    /// <summary>Gives the controller an authenticated user with the given id and role.</summary>
    public static T WithUser<T>(this T controller, Guid userId, UserRole role = UserRole.User)
        where T : ControllerBase
    {
        var identity = new ClaimsIdentity(
            new[]
            {
                new Claim(AppClaimTypes.UserId, userId.ToString()),
                new Claim(AppClaimTypes.Role, role.ToString()),
            },
            authenticationType: "Test");

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) },
        };
        return controller;
    }
}
