using CampusConnect.Models;

namespace CampusConnect.Helpers;

/// <summary>Small helpers that turn enums into Bootstrap CSS classes and friendly text for the views.</summary>
public static class UiHelper
{
    public static string StatusBadge(ItemStatus s) => s switch
    {
        ItemStatus.Pending => "bg-warning-subtle text-warning-emphasis",
        ItemStatus.Rejected => "bg-danger-subtle text-danger-emphasis",
        ItemStatus.Open => "bg-success-subtle text-success-emphasis",
        ItemStatus.ClaimPending => "bg-warning-subtle text-warning-emphasis",
        ItemStatus.ClaimApproved => "bg-primary-subtle text-primary-emphasis",
        _ => "bg-secondary-subtle text-secondary-emphasis"
    };

    public static string StatusText(ItemStatus s) => s switch
    {
        ItemStatus.Pending => "Pending review",
        ItemStatus.Rejected => "Rejected",
        ItemStatus.ClaimPending => "Claim Pending",
        ItemStatus.ClaimApproved => "Claim Approved - Awaiting Return",
        ItemStatus.Resolved => "Returned",
        _ => s.ToString()
    };

    public static string TypeBadge(ItemType t) => t == ItemType.Lost ? "bg-danger" : "bg-primary";

    public static string ClaimBadge(ClaimStatus s) => s switch
    {
        ClaimStatus.Approved => "bg-primary",
        ClaimStatus.Completed => "bg-success",
        ClaimStatus.Rejected => "bg-danger",
        _ => "bg-warning text-dark"
    };

    public static string ScoreColor(int score) => score >= 70 ? "bg-success" : score >= 50 ? "bg-primary" : "bg-secondary";

    public static string TimeAgo(DateTime date)
    {
        var span = DateTime.Now - date;
        if (span.TotalMinutes < 1) return "just now";
        if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes} min ago";
        if (span.TotalHours < 24) return $"{(int)span.TotalHours} h ago";
        if (span.TotalDays < 30) return $"{(int)span.TotalDays} d ago";
        return date.ToString("dd MMM yyyy");
    }
}
