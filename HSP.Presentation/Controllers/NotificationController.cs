using AutoMapper;
using HSP.BAL.Interface;
using HSP.DAL.Interface;
using HSP.DAL.Model;
using HSP.Presentation.Dto;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HSP.Presentation.Controllers
{
    public class NotificationsController : Controller
    {
        private readonly IRequestRepo _requestRepo;
        private readonly  IHttpContextAccessor _contextAccessor;
        private readonly IMapper _Mapper;
        private readonly IRequestService _requestService;
        private readonly IRatingRepo _ratingRepo;
        public NotificationsController(IRequestRepo requestRepo,IHttpContextAccessor httpContextAccessor,IMapper mapper,IRequestService requestService,IRatingRepo ratingRepo)
        {
            _requestRepo = requestRepo;
            _contextAccessor = httpContextAccessor;
            _Mapper=mapper;
            _requestService=requestService;
            _ratingRepo=ratingRepo;
        }
        public async Task<IActionResult> Index()
        {
            var currentUserId = _contextAccessor.HttpContext.User
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var requests =await _requestRepo.GetTableAsNoTracking().Include(x=>x.ServiceProvider).Include(x=>x.Rating).Include(x=>x.service).Where(x => x.CustomerId == currentUserId).ToListAsync();
            if (requests != null)
            {
                var getRequestDto = _Mapper.Map<List<GetRequestDto>>(requests);
                return View(getRequestDto);
            }
            return View(); 

            
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(Guid id)
        {
            
            var request = await _requestRepo.GetTableAsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (request == null)
            {
                TempData["Error"] = "Request not found.";
                return RedirectToAction("Index");
            }

           
            var timeDifference = request.ReservationDate - DateTime.UtcNow;

            if (timeDifference.TotalHours < 1)
            {
                TempData["Error"] = "You can only cancel a reservation at least 1 hour before the scheduled time.";
                return RedirectToAction("Index");
            }

      
            request.statue = "Canceled";

            await  _requestRepo.UpdateAsync(request);
            await _requestRepo.SaveChangesAsync();

            TempData["Success"] = "Reservation canceled successfully.";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Rate(Guid id)
        {
            var request = await _requestRepo.GetTableAsNoTracking()
                .Include(x => x.ServiceProvider)
                .Include(x => x.service)
                .Include(x=>x.Rating)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (request == null || request.statue != "Completed" || request.Rating != null)
            {
                TempData["Error"] = "This request is not available for rating.";
                return RedirectToAction("Index");
            }

            var model = _Mapper.Map<GetRequestDto>(request);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SubmitRating(Guid RequestId, int Score, string Comment)
        {
            
            if (Score < 1 || Score > 5)
            {
                TempData["Error"] = "Rating must be between 1 and 5 stars.";
                return RedirectToAction(nameof(Rate), new { id = RequestId });
            }

           
            var request = await _requestRepo.GetTableAsNoTracking()
                                            .FirstOrDefaultAsync(x => x.Id == RequestId);

            if (request == null || request.statue != "Completed" || request.Rating != null)
            {
                TempData["Error"] = "The request cannot be rated or has already been rated.";
                return RedirectToAction("Index");
            }


            var newRating = new Rating 
            {
             
                RequestId = RequestId,
                Score = Score, 
                Comment = Comment,
              
            };


            await _ratingRepo.AddAsync(newRating);
            await _ratingRepo.SaveChangesAsync();


            await _requestService.UpdateServiceProviderRating(request.ServiceProviderId);

            TempData["Success"] = "Thank you for your rating!";
            return RedirectToAction("Index");
        }


    }
}
