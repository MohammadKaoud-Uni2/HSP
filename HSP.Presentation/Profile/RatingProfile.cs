using AutoMapper;
using HSP.DAL.Model;
using HSP.Presentation.Dto;
using System.Reflection;

namespace HSP.Presentation.Profiles
{
    public class RatingProfile:Profile
    {
        public RatingProfile()
        {
            CreateMap<Rating, RatingDto>().ForMember(x => x.ServiceProviderName, opt => opt.MapFrom(x => x.Request.ServiceProvider.UserName))
                .ForMember(x => x.CustomerName, opt => opt.MapFrom(x => x.Request.Customer.UserName))
                .ForMember(x => x.ServiceName, opt => opt.MapFrom(x => x.Request.service.Name))
                .ForMember(x => x.ReservationDate, opt => opt.MapFrom(x => x.Request.ReservationDate))
                .ForMember(x => x.RequestId, opt => opt.MapFrom(x => x.RequestId));
                
                
            
        }
    }
}
