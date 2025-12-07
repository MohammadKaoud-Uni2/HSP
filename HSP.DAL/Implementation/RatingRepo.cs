using HSP.DAL.Interface;
using HSP.DAL.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HSP.DAL.Implementation
{
    public  class RatingRepo:GenericRepo<Rating>,IRatingRepo
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<Rating> _ratingSet;
        public RatingRepo(ApplicationDbContext context):base(context) {
        
            _context = context;
            _ratingSet=_context.Ratings;
        }

    }
}
