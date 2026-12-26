using System.Security.Claims;
using CampusConnect.Models;

namespace CampusConnect.Helpers;

public static class UserExtensions
{
    /// <summary>Id of the logged-in user (stored in the login cookie).</summary>
    public static int GetUserId(this ClaimsPrincipal user)
        => int.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

    public static bool IsAdmin(this ClaimsPrincipal user) =>
        user.IsInRole(Roles.Admin) &&
        string.Equals(user.FindFirst(ClaimTypes.Email)?.Value, Roles.AdminEmail, StringComparison.Ordinal);
}
