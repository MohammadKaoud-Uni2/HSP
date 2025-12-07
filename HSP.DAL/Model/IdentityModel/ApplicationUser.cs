using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HSP.DAL.Model.IdentityModel
{


   
    public abstract class ApplicationUser : IdentityUser
    {
        public bool? IsActive { get; set; } = true;

    }

    public class Customer : ApplicationUser
    {
        public string ShippingAddress { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public decimal LoyaltyPoints { get; set; }
    }

    public class ServiceProvider : ApplicationUser
    {
        public int YearsExperience { get; set; }
        public string CompanyName { get; set; }
        public string BusinessLicense { get; set; }
        
        public decimal? Rating { get; set; }
        public List<string> CoveredAreas { get; set; }
        public ICollection<Service> Services { get; set; }
      
    }
    public class Admin : ApplicationUser
    {

    }
}
