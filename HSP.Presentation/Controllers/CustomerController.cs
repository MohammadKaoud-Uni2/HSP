using AutoMapper;
using HSP.DAL;
using HSP.DAL.Interface;
using HSP.DAL.Model.IdentityModel;
using HSP.Presentation.Dto;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HSP.Presentation.Controllers
{
    public class CustomerController : Controller
    {
       
        private readonly ICategoryRepo _categoryRepo;
        private readonly IServiceRepo _serviceRepo;
        private readonly UserManager<ApplicationUser> _userManager;

        private readonly IMapper _mapper;



        public CustomerController(ICategoryRepo categoryRepo, IServiceRepo serviceRepo, UserManager<ApplicationUser> userManager,IMapper mapper)
        {
            _categoryRepo = categoryRepo;
            _serviceRepo = serviceRepo;
            _userManager = userManager;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] ServiceProviderFilterDto? filter)
        {
            var categoriesList = await _categoryRepo.GetTableAsNoTracking()
                 .Select(c => c.Name)
                 .Distinct()
                 .OrderBy(c => c)
                 .ToListAsync();

            var servicesList = await _serviceRepo.GetTableAsNoTracking()
                .Select(s => new { s.Id, s.Name })
                .ToListAsync();

            ViewBag.Services = servicesList;
            ViewBag.Categories = categoriesList;

            var query = _userManager.Users
                .OfType<DAL.Model.IdentityModel.ServiceProvider>()

                .Include(p => p.Services)
                    .ThenInclude(s => s.Category)

              
                .AsQueryable();


          
            if (!string.IsNullOrEmpty(filter.Area))
            {
                query = query.Where(p => p.CoveredAreas.Contains(filter.Area));
            }

            if (!string.IsNullOrEmpty(filter.Category))
            {
                query = query.Where(p => p.Services.Any(s => s.Category.Name == filter.Category));
            }

            if (!string.IsNullOrEmpty(filter.Service))
            {
                query = query.Where(p => p.Services.Any(s => s.Name == filter.Service));
            }


        
            if (filter.MaxPrice.HasValue)
            {
               
                if (!string.IsNullOrEmpty(filter.Service))
                {
                   
                    query = query.Where(p => p.Services.Any(s =>
                        s.Name == filter.Service &&
                        s.Price <= filter.MaxPrice.Value
                    ));
                }
            
            }



            var providers = await query.Select(p => new ServiceProviderListDto
            {
                Id = Guid.Parse(p.Id), 
                Name = p.UserName, 
                YearsExperience = p.YearsExperience,
                Rating = p.Rating,
                Services = _mapper.Map<List<ServiceDto>>(p.Services), 
                CoveredAreas = p.CoveredAreas,

               

                
            }).ToListAsync();

            return View(providers);
        }
    }
}
