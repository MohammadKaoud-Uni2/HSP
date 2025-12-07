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
    public  class ServiceRepo:GenericRepo<Service>,IServiceRepo
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<Service> _services;
        public ServiceRepo(ApplicationDbContext context):base(context)
        {
            _services = context.Services;

        }
    }
}
