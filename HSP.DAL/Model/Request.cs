using HSP.DAL.Model.IdentityModel;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HSP.DAL.Model
{
    public  class Request
    {
        public Guid Id { get; set; }
        public ServiceProvider ServiceProvider { get; set; }
        public string  ServiceProviderId { get; set; }
        public Customer Customer { get; set; }
        public string CustomerId { get; set; }
        public DateTime RequestDate { get; set; }
        public Service service { get; set; }
        public Guid serviceId { get; set; }
       
        public DateTime ReservationDate { get; set; }
        public string statue { get; set; }
        public string ?Description { get; set; }




        public string? RejectionReason { get; set; }

        public DateTime? ReservationUpdatedAt { get; set; }

        public Rating? Rating { get; set; }
        public  Guid RatingId { get; set; }


        public bool IsRead { get; set; } = true;
        public bool IsChanged { get; set; } = false;

    }
}
