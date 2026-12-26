using System.Security.Claims;
using CampusConnect.Data;
using CampusConnect.Helpers;
using CampusConnect.Models;
using CampusConnect.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusConnect.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _configuration;
    private readonly PasswordHasher<User> _hasher = new();

    public AccountController(AppDbContext db, IConfiguration configuration)
    {
        _db = db;
        _configuration = configuration;
    }

    // ---------- Register ----------
    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Dashboard");
        return View(new RegisterViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var email = vm.Email.Trim().ToLowerInvariant();
        var studentId = vm.StudentId.Trim().ToUpperInvariant();
        var universityDomain = _configuration["CampusConnect:UniversityEmailDomain"]?.Trim().TrimStart('@');
        if (!string.IsNullOrEmpty(universityDomain) &&
            !email.EndsWith("@" + universityDomain, StringComparison.OrdinalIgnoreCase))
            ModelState.AddModelError(nameof(vm.Email), "Use your university email address.");

        if (await _db.Users.AnyAsync(u => u.Email == email))
            ModelState.AddModelError(nameof(vm.Email), "This email is already registered.");
        if (await _db.Users.AnyAsync(u => u.StudentId == studentId))
            ModelState.AddModelError(nameof(vm.StudentId), "This student ID is already registered.");
        if (!ModelState.IsValid) return View(vm);

        var user = new User
        {
            FullName = vm.FullName.Trim(),
            Email = email,
            StudentId = studentId,
            Department = vm.Department?.Trim(),
            Phone = vm.Phone?.Trim(),
            Role = Roles.Student
        };
        user.PasswordHash = _hasher.HashPassword(user, vm.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        await SignInUserAsync(user, false);
        TempData["Success"] = "Welcome to CampusConnect! Your account has been created.";
        return RedirectToAction("Index", "Dashboard");
    }

    // ---------- Login / Logout ----------
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Dashboard");
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var email = vm.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null ||
            _hasher.VerifyHashedPassword(user, user.PasswordHash, vm.Password) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Invalid email or password.");
            return View(vm);
        }

        if (!user.IsActive)
        {
            ModelState.AddModelError("", "Your account has been deactivated. Please contact the admin.");
            return View(vm);
        }

        await SignInUserAsync(user, vm.RememberMe);

        if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
            return Redirect(vm.ReturnUrl);

        return user.Role == Roles.Admin &&
               string.Equals(user.Email, Roles.AdminEmail, StringComparison.OrdinalIgnoreCase)
            ? RedirectToAction("Index", "Admin")
            : RedirectToAction("Index", "Dashboard");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied() => View();

    // ---------- Profile ----------
    [Authorize, HttpGet]
    public async Task<IActionResult> Profile()
    {
        var user = await _db.Users.FindAsync(User.GetUserId());
        if (user == null) return NotFound();
        return View(new ProfileViewModel
        {
            FullName = user.FullName, Phone = user.Phone, Department = user.Department,
            Email = user.Email, StudentId = user.StudentId
        });
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileViewModel vm)
    {
        var user = await _db.Users.FindAsync(User.GetUserId());
        if (user == null) return NotFound();

        vm.Email = user.Email;
        vm.StudentId = user.StudentId;
        if (!ModelState.IsValid) return View(vm);

        user.FullName = vm.FullName.Trim();
        user.Phone = vm.Phone?.Trim();
        user.Department = vm.Department?.Trim();
        await _db.SaveChangesAsync();

        await SignInUserAsync(user, true);   // refresh the name stored in the cookie
        TempData["Success"] = "Profile updated.";
        return RedirectToAction(nameof(Profile));
    }

    [Authorize, HttpGet]
    public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = await _db.Users.FindAsync(User.GetUserId());
        if (user == null) return NotFound();

        if (_hasher.VerifyHashedPassword(user, user.PasswordHash, vm.CurrentPassword) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(nameof(vm.CurrentPassword), "Current password is incorrect.");
            return View(vm);
        }

        user.PasswordHash = _hasher.HashPassword(user, vm.NewPassword);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Password changed successfully.";
        return RedirectToAction(nameof(Profile));
    }

    // ---------- helper: create the login cookie ----------
    private async Task SignInUserAsync(User user, bool remember)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email.Trim().ToLowerInvariant()),
            new(ClaimTypes.Role, user.Role)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = remember });
    }
}
