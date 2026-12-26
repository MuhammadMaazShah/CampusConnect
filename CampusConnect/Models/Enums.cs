namespace CampusConnect.Models;

public enum ItemType { Lost, Found }

public enum ItemStatus { Pending, Open, ClaimPending, ClaimApproved, Resolved, Rejected }

public enum ClaimStatus { Pending, Approved, Rejected, Completed }

public enum AbuseReportStatus { Pending, Reviewed, Dismissed }

public static class Roles
{
    public const string Admin = "Admin";
    public const string Student = "Student";
    public const string AdminEmail = "syedmaazshah01@gmail.com";
}
