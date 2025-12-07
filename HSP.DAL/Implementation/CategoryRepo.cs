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
    public  class CategoryRepo:GenericRepo<Category>,ICategoryRepo
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<Category> _categories;
        public CategoryRepo(ApplicationDbContext context):base(context) 
        {
            _context = context;
            _categories=_context.Categories;
        }


    }
}
