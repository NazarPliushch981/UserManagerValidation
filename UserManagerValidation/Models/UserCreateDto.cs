using System.ComponentModel.DataAnnotations;

namespace UserManagerValidation.Models
{
    public class UserCreateDto
    {
        [Required(ErrorMessage = "Імя обов'язкове")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Імя від 2 до 50 символів")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email обов'язковий")]
        [EmailAddress(ErrorMessage = "Невірний email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Вік обов'язковий")]
        [Range(18, 100, ErrorMessage = "Вік від 18 до 100 років")]
        public int Age { get; set; }
    }
}