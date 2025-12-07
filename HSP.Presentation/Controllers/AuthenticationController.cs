using HSP.DAL;
using HSP.DAL.Interface;
using HSP.DAL.Model;
using HSP.DAL.Model.IdentityModel;
using HSP.Presentation.Dto;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HSP.Controllers
{
    public class AuthenticationController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _context;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IServiceRepo _serviceRepo;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthenticationController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ApplicationDbContext context,
            IServiceRepo serviceRepo,
            IHttpContextAccessor httpContextAccessor,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _roleManager = roleManager;
            _serviceRepo= serviceRepo;
            _httpContextAccessor = httpContextAccessor;

        }

 
        [HttpGet]
        public  async Task<IActionResult> Register()
        {
            var services = await _serviceRepo.GetTableAsNoTracking().ToListAsync();
            ViewBag.Services = services;
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDto model)
        {
      
            if (await _userManager.FindByEmailAsync(model.Email) != null)
                ModelState.AddModelError("", "Email is already taken.");

            if (await _userManager.FindByNameAsync(model.UserName) != null)
                ModelState.AddModelError("", "Username is already taken.");

            if (!ModelState.IsValid)
                return View(model);

            ApplicationUser user;

          
            if (model.UserType == "Customer")
            {
                user = new Customer
                {
                    UserName = model.UserName,
                    Email = model.Email,
                    ShippingAddress = model.ShippingAddress,
                    DateOfBirth = model.DateOfBirth,
                    LoyaltyPoints = 0
                };
            }
            else if (model.UserType == "ServiceProvider")
            {
                var provider = new DAL.Model.IdentityModel.ServiceProvider
                {
                    UserName = model.UserName,
                    Email = model.Email,
                    YearsExperience = model.YearsExperience ?? 0,
                    CompanyName = model.CompanyName,
                    BusinessLicense = model.BusinessLicense,
                    CoveredAreas = model.CoveredAreas,
                  
                    Rating = 0
                };

                user = provider;
            }
            else
            {
                ModelState.AddModelError("", "Invalid user type.");
                return View(model);
            }

        
            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }

         
            if (!await _roleManager.RoleExistsAsync(model.UserType))
                await _roleManager.CreateAsync(new IdentityRole(model.UserType));

            await _userManager.AddToRoleAsync(user, model.UserType);


            if (user is DAL.Model.IdentityModel.ServiceProvider providerUser)
            {
                var selectedServices = new List<Service>();

                if (model.SelectedServices != null && model.SelectedServices.Any())
                {
                    selectedServices = await _context.Services
                        .Where(s => model.SelectedServices.Contains(s.Id.ToString()))
                        .ToListAsync();
                }

              

                var dbProvider = await _context.Users
                    .OfType<DAL.Model.IdentityModel.ServiceProvider>()
                    .Include(p => p.Services)
                    .FirstOrDefaultAsync(p => p.Id == user.Id);

                if (dbProvider != null)
                {
                    foreach (var service in selectedServices)
                    {
                        if (!dbProvider.Services.Any(x => x.Id == service.Id))
                            dbProvider.Services.Add(service);
                    }

                    await _context.SaveChangesAsync();
                }
            }


            await _signInManager.SignInAsync(user, false);
            return RedirectToAction("Index", "Home");
        }



        [HttpGet]
      
        public IActionResult Login()
        {
            return View();
        }

      
        [HttpPost]

        public async Task<IActionResult> Login(LoginDto model, string returnUrl = null)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                var result =await _userManager.CheckPasswordAsync(user, model.Password);

                if (result) { 
                  await _signInManager.SignInAsync(user, isPersistent: true);


                    var roles = _httpContextAccessor.HttpContext.User.Identities.Select(x => x.FindFirst(ClaimTypes.Role).Value);
                   if (roles.Contains("Customer")){
                        return RedirectToAction("Index", "Customer");
                    }
                    if (roles.Contains("ServiceProvider"))
                    {
                        return RedirectToAction("list", "Request");
                    }
                    if (roles.Contains("Admin"))
                    {
                        return RedirectToAction("Dashboard", "Admin");
                    }


                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid login Credentails.");
                }
                
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return View(model);
            }

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

     
    }
}