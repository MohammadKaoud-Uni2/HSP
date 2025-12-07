using AutoMapper;
using HSP.DAL.Model;
using HSP.Presentation.Dto;

namespace HSP.Presentation.Profiles
{
    public class RequestProfile:Profile
    {
        public RequestProfile()
        {
            CreateMap<Request, GetRequestDto>().ForMember(x => x.ServiceProviderName, opt => opt.MapFrom(x => x.ServiceProvider.UserName))
                .ForMember(x => x.CustomerName, opt => opt.MapFrom(x => x.Customer.UserName)).ForMember(x => x.serviceName, opt => opt.MapFrom(x => x.service.Name))
                .ForMember(x => x.RatingScore, opt => opt.MapFrom(x => x.Rating.Score));
        }

    }
}
