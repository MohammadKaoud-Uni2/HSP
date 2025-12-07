namespace HSP.Presentation.Dto
{
    public class RatingDto
    {
        public Guid Id { get; set; } 
        public int Score { get; set; }
        public string Comment { get; set; }
        public DateTime RatedAt { get; set; }

     
        public Guid RequestId { get; set; }
        public DateTime ReservationDate { get; set; }

      
        public string CustomerName { get; set; }
        public string ServiceProviderName { get; set; }
        public string ServiceName { get; set; }
    }
}
