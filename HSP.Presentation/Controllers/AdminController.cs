using AutoMapper;
using HSP.DAL.Interface;
using HSP.DAL.Model;
using HSP.DAL.Model.IdentityModel;
using HSP.Presentation.Dto;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HSP.Presentation.Controllers
{
    public class AdminController : Controller
    {
        private readonly IServiceRepo _serviceRepo;
        private readonly IRequestRepo _requestRepo;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRatingRepo _ratingRepo;
        private readonly IMapper _mapper;
        private readonly ICategoryRepo _categoryRepo;
       public  AdminController(IServiceRepo serviceRepo, IRequestRepo requestRepo, UserManager<ApplicationUser> userManager,IRatingRepo ratingRepo,IMapper mapper,ICategoryRepo categoryRepo)
        {
            _serviceRepo = serviceRepo;
            _requestRepo = requestRepo;
            _userManager = userManager;
            _ratingRepo = ratingRepo;
            _mapper = mapper;
            _categoryRepo = categoryRepo;
        }

        public  async Task<IActionResult> Dashboard()
        {
            var allRequests = await _requestRepo.GetTableAsNoTracking().Include(x=>x.Customer).Include(x=>x.Rating).Include(x=>x.ServiceProvider).Include(x=>x.service).ToListAsync(); 
            var allServices = await _serviceRepo.GetTableAsNoTracking().Include(x=>x.ServiceProviders).ToListAsync() ;
            var providers = await _userManager.GetUsersInRoleAsync("ServiceProvider");
            var customers = await _userManager.GetUsersInRoleAsync("Customer");

          
            ViewBag.UsersCount = customers.Count;
            ViewBag.ProvidersCount = providers.Count;
            ViewBag.ReservationsCount = allRequests.Count();



            var ratedRequests = allRequests.Where(r => r.Rating != null && r.Rating.Score > 0);
            ViewBag.Reviews = ratedRequests.Any() ? ratedRequests.Average(r => r.Rating.Score).ToString("0.0") : "0.0";

           
            var statusData = allRequests
                .GroupBy(r => r.statue ?? "Pending") 
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToList();

            ViewBag.StatusLabels = JsonSerializer.Serialize(statusData.Select(x => x.Status).ToList());
            ViewBag.StatusValues = JsonSerializer.Serialize(statusData.Select(x => x.Count).ToList());



            var topServices = allRequests
                .Where(r => r.service != null)
                .GroupBy(r => r.service.Name)
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToList();

            ViewBag.ServiceLabels = JsonSerializer.Serialize(topServices.Select(x => x.Name));
            ViewBag.ServiceValues = JsonSerializer.Serialize(topServices.Select(x => x.Count));

           
            var recentRequests = allRequests
                .OrderByDescending(r => r.RequestDate)
                .Take(5)
                .ToList();

            return View(recentRequests);
        }
        [HttpGet]
        public async Task<IActionResult> UsersList()
        {

            var users = await _userManager.Users.Where(x => x is Customer || x is DAL.Model.IdentityModel.ServiceProvider).ToListAsync();
     
            return View(users);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();
            user.IsActive= user.IsActive==true?user.IsActive=false:user.IsActive=true;
           

            await _userManager.UpdateAsync(user);
            return RedirectToAction(nameof(UsersList));
        }





        [HttpGet]
       
        public async Task<IActionResult> ServiceList()
        {
            var services = await _serviceRepo.GetTableAsNoTracking().Include(x=>x.Category).Include(x=>x.ServiceProviders).Include(x=>x.Requests).ToListAsync(); 
            return View(services);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

      
        public async Task<IActionResult> UpsertService(Service service)
        {

            if (ModelState.IsValid)
            {
                if (service.Id == Guid.Empty)
                {
                    
                    await _serviceRepo.AddAsync(service);
                    await _serviceRepo.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Service '{service.Name}' created successfully!";
                }
                else
                {
                    await _serviceRepo.UpdateAsync(service);
                    await _serviceRepo.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Service '{service.Name}' updated successfully!";
                }

                return RedirectToAction(nameof(ServiceList));
            }

            
            return View(service);
        }

            
   
        
        [HttpGet]
        public async Task<IActionResult> UpsertService(Guid? id)
        {

            var categories = await _categoryRepo.GetTableAsNoTracking()
                                         .OrderBy(c => c.Name)
                                         .ToListAsync();
            ViewBag.Categories = categories; 

            if (id == null)
            {
              
                return View(new Service());
            }


            var service = await _serviceRepo.GetTableAsNoTracking()
                .Include(x => x.Category) 
                .FirstOrDefaultAsync(x => x.Id == id);

            if (service == null)
            {
                TempData["ErrorMessage"] = "Service not found.";
                return NotFound();
            }

            return View(service);
        }

        [HttpGet]
        public async Task<IActionResult> ReviewsList()
        {
            var ratings = await _ratingRepo.GetTableAsNoTracking()
                .AsNoTracking()
                .Include(r => r.Request)
                    .ThenInclude(req => req.Customer)
                .Include(r => r.Request)
                    .ThenInclude(req => req.ServiceProvider)
                .Include(r => r.Request)
                    .ThenInclude(req => req.service)
                
                .ToListAsync();

           
            var model =_mapper.Map<List<RatingDto>>(ratings);

            return View(model);
        }

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRating(Guid id)
        {
            var ratingToDelete = await _ratingRepo.GetTableAsNoTracking().Include(x=>x.Request).ThenInclude(x=>x.ServiceProvider).FirstOrDefaultAsync(x => x.Id == id);

            if (ratingToDelete == null)
            {
                TempData["ErrorMessage"] = " Rating Does not exist.";
                return RedirectToAction(nameof(ReviewsList));
            }

            var serviceProviderId = ratingToDelete.Request.ServiceProviderId; 

           await _ratingRepo.DeleteAsync(ratingToDelete);
            await _ratingRepo.SaveChangesAsync();

         

            TempData["SuccessMessage"] = "Success Rating Operation";
            return RedirectToAction(nameof(ReviewsList));
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteService(Guid id)
        {
            var serviceToDelete = await _serviceRepo.GetTableAsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);
         
            if (serviceToDelete == null)
            {
                TempData["ErrorMessage"] = "Service not found.";
                return RedirectToAction(nameof(ServiceList));
            }


            await _serviceRepo.DeleteAsync(serviceToDelete);
            
            TempData["SuccessMessage"] = $"Service '{serviceToDelete.Name}' deleted successfully!";
            return RedirectToAction(nameof(ServiceList));
        }
    }
}
