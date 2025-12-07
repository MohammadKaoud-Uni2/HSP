using System.ComponentModel.DataAnnotations;

namespace HSP.Presentation.Dto
{
    public class ServiceProviderDto
    {
        public string Id { get; set; }

        [Required]
        [Display(Name = "Company Name")]
        public string CompanyName { get; set; }

        [Required]
        [Display(Name = "Business License")]
        public string BusinessLicense { get; set; }

        [Required]
        [Display(Name = "Years of Experience")]
        public int YearsExperience { get; set; }

        [Required]
        [Display(Name = "Covered Areas (comma separated)")]
        public string CoveredAreas { get; set; }

        public List<ServiceDto> Services { get; set; }

        public decimal? Rating { get; set; }
    }
}
