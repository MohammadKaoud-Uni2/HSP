namespace HSP.Presentation.Dto
{
    public class ServiceProviderFilterDto
    {
        public string? Area { get; set; }
        public string? Service { get; set; }
        public decimal? MaxPrice { get; set; }
      
        public string? Category { get; set; }
    }
    public class ServiceProviderListDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int YearsExperience { get; set; }
        public decimal? Rating { get; set; }
        public List<string> CoveredAreas { get; set; }

        public List<ServiceDto> Services {  get; set; }
    }

}
