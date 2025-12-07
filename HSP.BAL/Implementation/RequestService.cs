using HSP.BAL.Interface;
using HSP.DAL.Implementation;
using HSP.DAL.Interface;
using HSP.DAL.Model.IdentityModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HSP.BAL.Implementation
{
    public  class RequestService : IRequestService
    {
        private readonly IRequestRepo _requestRepo;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRatingRepo _ratingRepo; 
        public RequestService(IRequestRepo requestRepo,UserManager<ApplicationUser> userManager,IRatingRepo ratingRepo)
        {
            _requestRepo = requestRepo;
            _userManager = userManager;
            _ratingRepo = ratingRepo;
            
        }
        public async Task UpdateServiceProviderRating(string providerId)
        {
            var ratings = _requestRepo.GetTableAsNoTracking().Include(x=>x.Rating)
        .Where(x => x.ServiceProviderId == providerId)
        .Select(x=>x.Rating.Score);
        

            if (!ratings.Any())
                return;

            var avgRating = ratings.Average();

           
            var provider=(ServiceProvider)await _userManager.FindByIdAsync(providerId.ToString());

            provider.Rating = Math.Round((decimal)avgRating, 2);

           await  _userManager.UpdateAsync(provider);
          await  _requestRepo.SaveChangesAsync();
        }
    }
}
