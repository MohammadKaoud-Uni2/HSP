namespace HSP.Presentation.Dto
{
    public class ServiceDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string category { get; set; }
        public decimal Price { get; set; }
        public string Unit { get; set; } = "Hour";
    }
}
