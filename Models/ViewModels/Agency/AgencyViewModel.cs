namespace CastingCompany.Models.ViewModels.Agency
{
    public class AgencyViewModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }
}
