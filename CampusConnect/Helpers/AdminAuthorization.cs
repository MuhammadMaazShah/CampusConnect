using System.Security.Claims;
using CampusConnect.Models;
using Microsoft.AspNetCore.Authorization;

namespace CampusConnect.Helpers;

public static class AdminAuthorization
{
    public const string PolicyName = "ExclusiveAdministrator";

    public static void Configure(AuthorizationOptions options)
    {
        options.AddPolicy(PolicyName, policy =>
            policy.RequireRole(Roles.Admin)
                .RequireClaim(ClaimTypes.Email, Roles.AdminEmail));
    }
}
