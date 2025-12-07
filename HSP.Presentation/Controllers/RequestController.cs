using HSP.DAL;
using HSP.DAL.Interface;
using HSP.DAL.Model;
using HSP.Presentation.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using System.Security.Claims;

namespace HSP.Presentation.Controllers
{
    
    public class RequestController : Controller
    {
        private readonly ApplicationDbContext applicationDbContext;

        private readonly IServiceRepo _serviceRepo; 
        private readonly IRequestRepo _requestRepo;
       
       
        public RequestController(ApplicationDbContext context,IServiceRepo serviceRepo ,IRequestRepo requestRepo)
        {
            applicationDbContext = context;
            _serviceRepo = serviceRepo;
            _requestRepo = requestRepo;
        }

        [HttpGet]
        public async Task<IActionResult> CreateRequest(Guid providerId, string serviceName)
        {
            var provider = await applicationDbContext.Users
                .OfType<DAL.Model.IdentityModel.ServiceProvider>().FirstOrDefaultAsync(x => x.Id == providerId.ToString());
                

            var service = await _serviceRepo.GetTableAsNoTracking()
                .FirstOrDefaultAsync(s => s.Name == serviceName);

            var model = new CreateRequestDto
            {
                ProviderId = providerId.ToString(),
                ProviderName = provider.UserName,
                ServiceId = service.Id.ToString(),
                ServiceName = serviceName
            };

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> CreateRequest(CreateRequestDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier).Value;
            var request =await _requestRepo.GetTableAsNoTracking().FirstOrDefaultAsync(x => x.ReservationDate == dto.ReservationDate&&x.ServiceProviderId==dto.ProviderId);
            if (request != null)
            {
                ModelState.AddModelError("ReservationDate", "There is Another Reservation in the same Date");
                
                return View("CreateRequest",dto);

            }

            var req = new Request
            {
                Id = Guid.NewGuid(),
                CustomerId = userId,
                ServiceProviderId = dto.ProviderId,
                serviceId = Guid.Parse(dto.ServiceId),
                ReservationDate = dto.ReservationDate,
                statue = "Pending",
                RequestDate = DateTime.UtcNow
            };

           await  _requestRepo.AddAsync(req);
            await _requestRepo.SaveChangesAsync();

            return RedirectToAction("Index", "Customer");
        }


        public async Task<IActionResult> list()
        {
            var providerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var requests = await _requestRepo.GetTableAsNoTracking()
                .Include(x => x.Customer)
                .Include(x => x.service)
                .Where(x => x.ServiceProviderId == providerId)
                .OrderByDescending(x => x.RequestDate)
                .ToListAsync();

            return View(requests);
        }

        [HttpPost]
        public async Task<IActionResult> Accept(Guid id)
        {
            var req = await _requestRepo.GetByIdAsync(id);
            if (req == null) return NotFound();

            req.statue = "Accepted";
            req.RejectionReason = null;

            await _requestRepo.UpdateAsync(req);
            await _requestRepo.SaveChangesAsync();

            return RedirectToAction("list");
        }

   
        [HttpPost]
        public async Task<IActionResult> Reject(Guid id, string reason)
        {
            var req = await _requestRepo.GetByIdAsync(id);
            if (req == null) return NotFound();

            req.statue = "Rejected";
            req.RejectionReason = reason;

            await _requestRepo.UpdateAsync(req);
            await _requestRepo.SaveChangesAsync();

            return RedirectToAction("list");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateReservation(Guid id, DateTime newDate)
        {
            var req = await _requestRepo.GetByIdAsync(id);
            if (req == null) return NotFound();

            if (newDate < DateTime.Now)
            {
                TempData["Error"] = "Reservation cannot be set in the past.";
                return RedirectToAction("List");
            }

            req.ReservationDate = newDate;
            req.ReservationUpdatedAt = DateTime.Now;
            req.IsChanged = true;
            req.IsRead = false; 

            await _requestRepo.UpdateAsync(req);
            await _requestRepo.SaveChangesAsync();

            TempData["Success"] = "Reservation date updated successfully.";
            return RedirectToAction("List");
        }



        [HttpPost]
        public async Task<IActionResult> Complete(Guid id)
        {
            var req = await _requestRepo.GetByIdAsync(id);
            if (req == null) return NotFound();

            req.statue = "Completed";

            await _requestRepo.UpdateAsync(req);
            await _requestRepo.SaveChangesAsync();

            return RedirectToAction("list");
        }

    }

}
