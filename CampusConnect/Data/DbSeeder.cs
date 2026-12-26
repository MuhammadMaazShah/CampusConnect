using CampusConnect.Models;

namespace CampusConnect.Data;

/// <summary>Adds the standard report categories when none exist.</summary>
public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Categories.Any()) return;

        var categories = new[]
        {
            new Category { Name = "Electronics", Icon = "bi-phone" },
            new Category { Name = "Books & Notes", Icon = "bi-book" },
            new Category { Name = "ID & Cards", Icon = "bi-person-vcard" },
            new Category { Name = "Keys", Icon = "bi-key" },
            new Category { Name = "Bags", Icon = "bi-backpack" },
            new Category { Name = "Clothing", Icon = "bi-bag" },
            new Category { Name = "Wallets", Icon = "bi-wallet2" },
            new Category { Name = "Accessories", Icon = "bi-headphones" },
            new Category { Name = "Sports", Icon = "bi-trophy" },
            new Category { Name = "Other", Icon = "bi-box-seam" }
        };

        db.Categories.AddRange(categories);
        db.SaveChanges();
    }
}
