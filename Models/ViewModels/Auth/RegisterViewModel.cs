using System.ComponentModel.DataAnnotations;

namespace CastingCompany.Models.ViewModels.Auth
{
    public class RegisterViewModel
    {
        [Required]
        public string Username { get; set; } = null!;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = null!;
        [Required]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match")]
        public string Confirmpassword { get; set; } = null!;
    }
}

