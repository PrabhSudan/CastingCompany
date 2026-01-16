using System.ComponentModel.DataAnnotations;

namespace CastingCompany.Models.ViewModels.Freelancer
{
    public class FreelancerViewModel
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        public string? FullName { get; set; }
        [Required]
        public string? Email { get; set; }
        [Required]
        public string? Phone { get; set; }
        [Required]
        public string? Country { get; set; }
        [Required]
        public string? City { get; set; }
        [Required]
        public string? Niche { get; set; }
        [Required]
        public string? ProfileImageUrl { get; set; }
        [Required]
        public string? ProfileDescription { get; set; }
        [Required]
        public string? ProfileLink { get; set; }
    }
}
