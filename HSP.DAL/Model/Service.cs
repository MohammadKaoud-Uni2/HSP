using HSP.DAL.Model.IdentityModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HSP.DAL.Model
{
    public  class Service
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public ICollection<ServiceProvider> ?ServiceProviders { get; set; }
        public ICollection<Request>? Requests { get; set; }
        public Guid ?CategoryId { get; set; }
        public Category ?Category { get; set; }
        public decimal Price { get; set; }
        public string Unit { get; set; } = "Hour";






    }
}
