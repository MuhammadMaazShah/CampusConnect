using System.ComponentModel.DataAnnotations;

namespace CampusConnect.ViewModels;

public class RegisterViewModel
{
    [Required, StringLength(100, MinimumLength = 3)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    [Required, EmailAddress, StringLength(150)]
    [Display(Name = "University email")]
    public string Email { get; set; } = "";

    [Required, StringLength(30)]
    [Display(Name = "Student ID")]
    public string StudentId { get; set; } = "";

    [StringLength(100)]
    public string? Department { get; set; }

    [Phone, StringLength(20)]
    [Display(Name = "Phone (optional)")]
    public string? Phone { get; set; }

    [Required, StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required, DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = "";
}

public class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}

public class ProfileViewModel
{
    [Required, StringLength(100, MinimumLength = 3)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    [StringLength(100)]
    public string? Department { get; set; }

    [Phone, StringLength(20)]
    public string? Phone { get; set; }

    // Read-only (shown but not editable)
    public string Email { get; set; } = "";
    public string StudentId { get; set; } = "";
}

public class ChangePasswordViewModel
{
    [Required, DataType(DataType.Password)]
    [Display(Name = "Current password")]
    public string CurrentPassword { get; set; } = "";

    [Required, StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
    [DataType(DataType.Password)]
    [Display(Name = "New password")]
    public string NewPassword { get; set; } = "";

    [Required, DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm new password")]
    public string ConfirmPassword { get; set; } = "";
}
