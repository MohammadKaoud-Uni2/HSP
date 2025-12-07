using System.ComponentModel.DataAnnotations;

namespace HSP.Presentation.Dto
{
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public string UserName { get; set; }


        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        [Required]
        public string UserType { get; set; } 

        
        public string ?ShippingAddress { get; set; }
        public DateTime? DateOfBirth { get; set; }

    
        public int? YearsExperience { get; set; }
        public string? CompanyName { get; set; }
        public string? BusinessLicense { get; set; }
        public string? ServiceType { get; set; }
        public List<string>? CoveredAreas { get; set; }
        public double? PricePerHour { get; set; }
 
        public string ?NewServiceType { get; set; }
        public List<string> ?SelectedServices { get; set; }
    }
}
