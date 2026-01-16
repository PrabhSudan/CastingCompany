using System.ComponentModel.DataAnnotations;

namespace CastingCompany.Models.ViewModels.Influencers
{
    public class InfluencerViewModel
    {
        [Key]
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? SocialMediaHandle { get; set; }
        public string? Platform { get; set; }
        public string? Niche { get; set; }
        public string? ProfileLink { get; set; }
    }
}
