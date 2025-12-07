using AutoMapper;
using HSP.DAL.Model;
using HSP.Presentation.Dto;

namespace HSP.Presentation.Profiles
{
    public class ServiceProfile:Profile
    {
        public ServiceProfile()
        {
            CreateMap<Service, ServiceDto>().ForMember(x => x.category, opt => opt.MapFrom(x => x.Category.Name));
        }
    }
}
