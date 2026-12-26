using System.Text.RegularExpressions;
using CampusConnect.Data;
using CampusConnect.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusConnect.Services;

public class MatchResult
{
    public Item Item { get; set; } = null!;
    public int Score { get; set; }                       // 0 - 100
    public List<string> Reasons { get; set; } = new();   // explains the score to the user
}

public interface IMatchingService
{
    Task<List<MatchResult>> FindMatchesAsync(Item item, int minScore = 40, int max = 5);
}

/// <summary>
/// Smart matching algorithm. A LOST item is compared with every open FOUND item (and vice versa)
/// and given a score out of 100:
///   Category        30 points  (same category)
///   Keywords        40 points  (shared words in title + description)
///   Location        15 points  (shared words in the location)
///   Date proximity  15 points  (found on / shortly after the day it was lost)
/// </summary>
public class MatchingService : IMatchingService
{
    private readonly AppDbContext _db;

    // Words that say nothing about the item
    private static readonly HashSet<string> StopWords = new()
    {
        "the","and","with","for","has","have","was","were","this","that","from","near","left","item","some",
        "inside","into","onto","its","are","not","but","you","your","been","very","also","there","found","lost"
    };

    public MatchingService(AppDbContext db) => _db = db;

    public async Task<List<MatchResult>> FindMatchesAsync(Item item, int minScore = 40, int max = 5)
    {
        if (item.Status is not ItemStatus.Open and not ItemStatus.ClaimPending)
            return new List<MatchResult>();

        var oppositeType = item.Type == ItemType.Lost ? ItemType.Found : ItemType.Lost;

        // LINQ: open reports of the opposite type, made by somebody else
        var candidates = await _db.Items
            .Include(i => i.Category)
            .Where(i => i.Type == oppositeType
                        && (i.Status == ItemStatus.Open || i.Status == ItemStatus.ClaimPending)
                        && i.ReportedById != item.ReportedById)
            .ToListAsync();

        return candidates
            .Select(c => Score(item, c))
            .Where(r => r.Score >= minScore)
            .OrderByDescending(r => r.Score)
            .Take(max)
            .ToList();
    }

    private static MatchResult Score(Item item, Item other)
    {
        var result = new MatchResult { Item = other };
        var lost = item.Type == ItemType.Lost ? item : other;
        var found = item.Type == ItemType.Found ? item : other;
        double score = 0;

        // 1. Category
        if (item.CategoryId == other.CategoryId)
        {
            score += 30;
            result.Reasons.Add("Same category");
        }

        // 2. Keywords in title + description
        var a = Tokenize(item.Title + " " + item.Description);
        var b = Tokenize(other.Title + " " + other.Description);
        var shared = a.Intersect(b).ToList();
        if (shared.Count > 0)
        {
            score += 40 * Overlap(a, b);
            result.Reasons.Add("Shared words: " + string.Join(", ", shared.Take(4)));
        }

        // 3. Location
        var la = Tokenize(item.Location);
        var lb = Tokenize(other.Location);
        if (la.Intersect(lb).Any())
        {
            score += 15 * Overlap(la, lb);
            result.Reasons.Add("Similar location");
        }

        // 4. Date: an item is normally found on or after the day it was lost
        var days = (found.DateOccurred.Date - lost.DateOccurred.Date).Days;
        if (days >= -1 && days <= 3) { score += 15; result.Reasons.Add("Dates are very close"); }
        else if (days >= 0 && days <= 7) { score += 10; result.Reasons.Add("Dates are close"); }
        else if (days >= 0 && days <= 14) { score += 5; }

        result.Score = (int)Math.Round(Math.Min(score, 100));
        return result;
    }

    /// <summary>Splits text into lower-case keywords (no short or common words).</summary>
    private static HashSet<string> Tokenize(string text) =>
        Regex.Split(text.ToLowerInvariant(), "[^a-z0-9]+")
             .Where(t => t.Length > 2 && !StopWords.Contains(t))
             .ToHashSet();

    /// <summary>Overlap coefficient: shared words divided by the size of the smaller set (0 to 1).</summary>
    private static double Overlap(HashSet<string> a, HashSet<string> b)
    {
        if (a.Count == 0 || b.Count == 0) return 0;
        return a.Intersect(b).Count() / (double)Math.Min(a.Count, b.Count);
    }
}
