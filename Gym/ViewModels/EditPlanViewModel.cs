using System.ComponentModel.DataAnnotations;

namespace Gym.ViewModels;

public class EditPlanViewModel
{
    public string Name { get; set; }

    [Required(ErrorMessage = "Description is required!")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Description length between 5 and 200")]
    public string Description { get; set; }

    [Required(ErrorMessage = "Description is required!")]
    [Range(1, 365, ErrorMessage = "Duration Must be between 1 and 365")]
    [Display(Name = "Duration (Days")]
    public int DurationDays { get; set; }

    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, 10000, ErrorMessage = "Price Must be greater than 0")]
    [Display(Name = "Price (EGP)")]
    public decimal Price { get; set; }

}
