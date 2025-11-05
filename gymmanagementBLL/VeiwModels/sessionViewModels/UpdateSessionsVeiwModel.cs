using System.ComponentModel.DataAnnotations;

namespace gymmanagementBLL.VeiwModels
{
    public class UpdateSessionsVeiwModel
    {
        [Required(ErrorMessage = "Trainer is required")]
        [Display(Name = "Trainer")]
        public int TrainerId { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        [Display(Name = "Start Date & Time")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        [Display(Name = "End Date & Time")]
        public DateTime EndDate { get; set; }


        [StringLength(500, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 500 characters")]
        [Required(ErrorMessage = "Description is required")]

        public string Description { get; set; } = null!;

    }
}
