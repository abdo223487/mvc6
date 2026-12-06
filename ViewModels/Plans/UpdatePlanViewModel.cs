using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels.Plans
{
    public class UpdatePlanViewModel
    {
        public string PlanName { get; set; } = default!;

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = default!;

        [Display(Name = "Duration (days)")]
        [Required]
        [Range(1, 365, ErrorMessage = "Duration must be 1 - 365 days")]
        public int DurationDays { get; set; }

        [Required]
        [Range(0.01, 1000000, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }
    }
}
