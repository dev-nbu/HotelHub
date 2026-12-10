using System.ComponentModel.DataAnnotations;

namespace HotelHub.Services.Hotels
{
    public class HotelMealPlanInput
    {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "Избери план за изхранване.")]
        public Guid? MealPlanId { get; set; }

        [Required(ErrorMessage = "Въведи цена за възрастен.")]
        [Range(0, 99999999.99, ErrorMessage = "Цената трябва да е положителна.")]
        public decimal? AdultPrice { get; set; }

        [Required(ErrorMessage = "Въведи цена за дете.")]
        [Range(0, 99999999.99, ErrorMessage = "Цената трябва да е положителна.")]
        public decimal? ChildPrice { get; set; }
    }
}