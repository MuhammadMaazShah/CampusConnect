using System.ComponentModel.DataAnnotations;
using CampusConnect.Models;
using CampusConnect.Services;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CampusConnect.ViewModels;

/// <summary>Validation rule: the date cannot be in the future.</summary>
public class NotFutureDateAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is DateTime date && date.Date > DateTime.Today)
            return new ValidationResult("The date cannot be in the future.");
        return ValidationResult.Success;
    }
}

/// <summary>Used by the Create and Edit item forms.</summary>
public class ItemFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = "";

    [Required, StringLength(1000, MinimumLength = 10, ErrorMessage = "Please describe the item in at least 10 characters.")]
    [DataType(DataType.MultilineText)]
    public string Description { get; set; } = "";

    public ItemType Type { get; set; } = ItemType.Lost;

    [Range(1, int.MaxValue, ErrorMessage = "Please choose a category.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Required, StringLength(150)]
    [Display(Name = "Location")]
    public string Location { get; set; } = "";

    [Required, DataType(DataType.Date), NotFutureDate]
    [Display(Name = "Date lost / found")]
    public DateTime DateOccurred { get; set; } = DateTime.Today;

    [StringLength(200)]
    [Display(Name = "Verification question")]
    public string? VerificationQuestion { get; set; }

    [StringLength(200)]
    [Display(Name = "Correct answer (kept private)")]
    public string? VerificationAnswer { get; set; }

    [Display(Name = "Photo")]
    public IFormFile? ImageFile { get; set; }

    public string? ExistingImagePath { get; set; }

    public List<SelectListItem> CategoryOptions { get; set; } = new();
}

/// <summary>Search page: filter values come in, results go out.</summary>
public class ItemFilterViewModel
{
    public string? Q { get; set; }
    public ItemType? Type { get; set; }
    public int? CategoryId { get; set; }
    public ItemStatus? Status { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public string? Sort { get; set; }
    public int Page { get; set; } = 1;

    public List<Item> Items { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
}

public class ItemDetailsViewModel
{
    public Item Item { get; set; } = null!;
    public bool IsOwner { get; set; }
    public bool IsAdmin { get; set; }
    public bool HasPendingClaim { get; set; }
    public List<MatchResult> Matches { get; set; } = new();
    public List<ItemAudit> AuditHistory { get; set; } = new();
}

public class ClaimFormViewModel
{
    public int ItemId { get; set; }
    public string ItemTitle { get; set; } = "";
    public string? VerificationQuestion { get; set; }

    [Required, StringLength(1000, MinimumLength = 10, ErrorMessage = "Please give at least 10 characters of proof.")]
    [DataType(DataType.MultilineText)]
    [Display(Name = "Proof of ownership")]
    public string Message { get; set; } = "";

    [StringLength(200)]
    [Display(Name = "Your answer")]
    public string? VerificationAnswer { get; set; }
}
