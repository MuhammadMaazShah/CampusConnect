using System.Security.Claims;
using CampusConnect.Controllers;
using CampusConnect.Data;
using CampusConnect.Helpers;
using CampusConnect.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CampusConnect.Tests;

public class AdminRoleSecurityTests
{
    [Fact]
    public async Task ReconcilePromotesOnlyTheConfiguredEmailAndPreservesUserData()
    {
        await using var db = CreateContext();
        var configuredAdmin = new User
        {
            FullName = "Configured account",
            Email = Roles.AdminEmail,
            StudentId = "A-1",
            PasswordHash = "existing-hash",
            Role = Roles.Student,
            IsActive = true
        };
        var previousAdmin = new User
        {
            FullName = "Previous administrator",
            Email = "previous@example.invalid",
            StudentId = "A-2",
            PasswordHash = "unchanged-hash",
            Role = Roles.Admin,
            IsActive = false
        };
        var similarEmail = new User
        {
            FullName = "Different account",
            Email = "syedmaazshah01+other@gmail.com",
            StudentId = "A-3",
            PasswordHash = "another-hash",
            Role = Roles.Admin
        };
        db.Users.AddRange(configuredAdmin, previousAdmin, similarEmail);
        await db.SaveChangesAsync();

        await AdminRoleSeeder.ReconcileAsync(db);

        Assert.Equal(Roles.Admin, configuredAdmin.Role);
        Assert.Equal(Roles.Student, previousAdmin.Role);
        Assert.Equal(Roles.Student, similarEmail.Role);
        Assert.Equal("existing-hash", configuredAdmin.PasswordHash);
        Assert.Equal("unchanged-hash", previousAdmin.PasswordHash);
        Assert.False(previousAdmin.IsActive);
    }

    [Fact]
    public async Task AdminPolicyAllowsOnlyTheConfiguredAdminRoleAndEmail()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthorization(AdminAuthorization.Configure);
        using var provider = services.BuildServiceProvider();
        var authorization = provider.GetRequiredService<IAuthorizationService>();

        var admin = CreatePrincipal(Roles.Admin, Roles.AdminEmail);
        var student = CreatePrincipal(Roles.Student, Roles.AdminEmail);
        var otherAdmin = CreatePrincipal(Roles.Admin, "student@example.invalid");
        var controllerPolicy = Assert.Single(typeof(AdminController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>());

        Assert.Equal(AdminAuthorization.PolicyName, controllerPolicy.Policy);
        Assert.True((await authorization.AuthorizeAsync(admin, null, AdminAuthorization.PolicyName)).Succeeded);
        Assert.False((await authorization.AuthorizeAsync(student, null, AdminAuthorization.PolicyName)).Succeeded);
        Assert.False((await authorization.AuthorizeAsync(otherAdmin, null, AdminAuthorization.PolicyName)).Succeeded);
    }

    private static ClaimsPrincipal CreatePrincipal(string role, string email) => new(
        new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.Role, role),
            new Claim(ClaimTypes.Email, email)
        }, "test"));

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }
}
