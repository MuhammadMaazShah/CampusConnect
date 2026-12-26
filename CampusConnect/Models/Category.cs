using System.ComponentModel.DataAnnotations;

namespace CampusConnect.Models;

public class Category
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; } = "";

    // Bootstrap Icons class, e.g. "bi-phone"
    [StringLength(50)]
    public string Icon { get; set; } = "bi-tag";

    public ICollection<Item> Items { get; set; } = new List<Item>();
}
