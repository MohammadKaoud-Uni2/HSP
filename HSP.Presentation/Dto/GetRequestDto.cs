using HSP.DAL.Model;
using HSP.DAL.Model.IdentityModel;

namespace HSP.Presentation.Dto
{
    public class GetRequestDto
    {
        public Guid Id { get; set; }

        public string ServiceProviderName { get; set; }
        public string CustomerName { get; set; }

        public DateTime RequestDate { get; set; }
        public string serviceName { get; set; }
    

        public DateTime ReservationDate { get; set; }
        public string statue { get; set; }
        public string? Description { get; set; }
      
        public string? RejectionReason { get; set; }
        public bool IsChanged { get; set; } = false;

        public DateTime ReservationUpdatedAt {  get; set; }
        public int RatingScore { get; set; }


    }
}
