using CampusConnect.Data;
using CampusConnect.Helpers;
using CampusConnect.Models;
using CampusConnect.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// MVC. The option below stops ASP.NET from treating every non-nullable string as [Required].
builder.Services.AddControllersWithViews(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

// Database (SQL Server + Entity Framework Core)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Cookie authentication
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;

        // Revoke cookies when an account is deactivated or its role changes.
        options.Events.OnValidatePrincipal = async context =>
        {
            var principal = context.Principal;
            var idText = principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var roleClaim = principal?.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            var emailClaim = principal?.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            if (!int.TryParse(idText, out var userId) || string.IsNullOrEmpty(roleClaim) || string.IsNullOrEmpty(emailClaim))
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync();
                return;
            }

            var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
            var user = await db.Users
                .Where(u => u.Id == userId)
                .Select(u => new { u.IsActive, u.Role, u.Email })
                .FirstOrDefaultAsync();
            if (user == null || !user.IsActive ||
                !string.Equals(user.Role, roleClaim, StringComparison.Ordinal) ||
                !string.Equals(user.Email, emailClaim, StringComparison.OrdinalIgnoreCase))
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync();
            }
        };
    });

builder.Services.AddAuthorization(AdminAuthorization.Configure);

// Our own services (dependency injection)
builder.Services.AddScoped<IMatchingService, MatchingService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IClaimWorkflowService, ClaimWorkflowService>();

var app = builder.Build();

// Apply schema changes without replacing the existing SQL Server database.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    await AdminRoleSeeder.ReconcileAsync(db);
    DbSeeder.Seed(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
