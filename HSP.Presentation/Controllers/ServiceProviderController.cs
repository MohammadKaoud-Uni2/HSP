using HSP.DAL.Model.IdentityModel;
using HSP.Presentation.Dto;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace HSP.Presentation.Controllers
{
    [Authorize(Roles = "ServiceProvider")]
    public class ServiceProviderController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ServiceProviderController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);

     
            if (user is not HSP.DAL.Model.IdentityModel.ServiceProvider sp)
                return BadRequest("Invalid user type.");

            var vm = new ServiceProviderDto
            {
                Id = sp.Id,
                CompanyName = sp.CompanyName,
                BusinessLicense = sp.BusinessLicense,
                YearsExperience = sp.YearsExperience,
            
                CoveredAreas = string.Join(", ", sp.CoveredAreas ?? new List<string>()),

        

                Rating = sp.Rating
            };

            return View(vm);
        }

     
        [HttpPost]
        public async Task<IActionResult> Profile(ServiceProviderDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

           
            var user = await _userManager.FindByIdAsync(model.Id);

            if (user is not HSP.DAL.Model.IdentityModel.ServiceProvider sp)
                return BadRequest("Invalid user type.");

            sp.CompanyName = model.CompanyName;
            sp.BusinessLicense = model.BusinessLicense;
            sp.YearsExperience = model.YearsExperience;

         

            sp.CoveredAreas = model.CoveredAreas.Split(',')
                                                 .Select(a => a.Trim())
                                                 .Where(a => !string.IsNullOrEmpty(a))
                                                 .ToList();

            var result = await _userManager.UpdateAsync(sp);

            if (!result.Succeeded)
            {
               
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
            }

            TempData["Success"] = "Profile updated successfully.";
            return RedirectToAction("Profile");
        }
    }
}
