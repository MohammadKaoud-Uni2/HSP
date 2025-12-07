using HSP.DAL.Interface;
using HSP.DAL.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace HSP.DAL.Implementation
{
    public  class RequestRepo:GenericRepo<Request>,IRequestRepo
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<Request> _requests;
       public RequestRepo(ApplicationDbContext context):base(context)
        {
            _context = context;
            _requests = _context.Requests;
        }


    }
}
