using System.ComponentModel.DataAnnotations;

namespace CastingCompany.Models.ViewModels.Auth
{
    public class LoginViewModel
    {
        [Required]
        public string Username { get; set; } = null!;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = null!;
    }
}
