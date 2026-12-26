using System.ComponentModel.DataAnnotations;

namespace CampusConnect.ViewModels;

public class AbuseReportFormViewModel
{
    public int ItemId { get; set; }

    [Required, StringLength(1000, MinimumLength = 10)]
    [Display(Name = "Why are you reporting this item?")]
    public string Details { get; set; } = "";
}
