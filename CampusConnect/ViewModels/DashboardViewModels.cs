using CampusConnect.Models;
using CampusConnect.Services;

namespace CampusConnect.ViewModels;

public class MatchSummary
{
    public Item MyItem { get; set; } = null!;
    public MatchResult Match { get; set; } = null!;
}

public class DashboardViewModel
{
    public string UserName { get; set; } = "";
    public int MyLost { get; set; }
    public int MyFound { get; set; }
    public int MyResolved { get; set; }
    public int MyPendingClaims { get; set; }
    public int CampusOpenItems { get; set; }
    public List<MatchSummary> Matches { get; set; } = new();
    public List<Item> RecentItems { get; set; } = new();
}

public class AdminDashboardViewModel
{
    public int TotalUsers { get; set; }
    public int TotalItems { get; set; }
    public int OpenItems { get; set; }
    public int ResolvedItems { get; set; }
    public int PendingReviewReports { get; set; }
    public int PendingClaims { get; set; }
    public int PendingAbuseReports { get; set; }
    public int LostCount { get; set;}
    public int FoundCount { get; set; }
    public List<string> CategoryLabels { get; set; } = new();
    public List<int> CategoryCounts { get; set; } = new();
    public List<string> MonthLabels { get; set; } = new();
    public List<int> MonthCounts { get; set; } = new();
    public List<ItemClaim> RecentClaims { get; set; } = new();
}

public class HomeViewModel
{
    public int TotalItems { get; set; }
    public int ResolvedItems { get; set; }
    public int TotalUsers { get; set; }
    public List<Item> LatestItems { get; set; } = new();
}

public class NotificationDropdownViewModel
{
    public int Unread { get; set; }
    public List<Notification> Latest { get; set; } = new();
}
