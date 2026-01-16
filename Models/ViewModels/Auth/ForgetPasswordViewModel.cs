using System.ComponentModel.DataAnnotations;

namespace CastingCompany.Models.ViewModels.Auth
{
    public class ForgetPasswordViewModel
    {
        [Required]
        public string? Username { get; set; }
        [Required]
        [MinLength(6)]
        public string? Newpassword { get; set; }
        [Required]
        [MinLength(6)]
        [Compare(nameof(Newpassword), ErrorMessage = "Passwords do not match")]
        public string? Confirmpassword { get; set; }
    }
}
