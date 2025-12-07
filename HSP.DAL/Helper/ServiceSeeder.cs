using HSP.DAL.Interface;
using HSP.DAL.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HSP.DAL.Helper
{
    public static class ServiceSeeder
    {
    
        public static async Task AddServices(ICategoryRepo categoryRepo, IServiceRepo serviceRepo)
        {
          
            if (!categoryRepo.GetTableAsNoTracking().Any() || !serviceRepo.GetTableAsNoTracking().Any())
            {
          

                var categoriesToAdd = new List<Category>
                {
                    new Category { Name = "Home Maintenance" },
                    new Category { Name = "Trades & Installation" },
                    new Category { Name = "Cleaning & Domestic" },
                    new Category { Name = "Moving & Logistics" },
                    new Category { Name = "Repair & Technical" }
                };

             
                if (!categoryRepo.GetTableAsNoTracking().Any())
                {
                    foreach (var category in categoriesToAdd)
                    {
                        await categoryRepo.AddAsync(category);
                    }
                    await categoryRepo.SaveChangesAsync();
                }

               
                var existingCategories = categoryRepo.GetTableAsNoTracking().ToDictionary(c => c.Name);


              

                var servicesToAdd = new List<Service>
                {
                 
                    new Service { Name = "Plumbing", CategoryId = existingCategories["Trades & Installation"].Id, Price = 75.00m, Unit = "Hour" },
                    new Service { Name = "Electrician", CategoryId = existingCategories["Trades & Installation"].Id, Price = 85.00m, Unit = "Hour" },
                    new Service { Name = "Carpentry", CategoryId = existingCategories["Trades & Installation"].Id, Price = 60.00m, Unit = "Hour" },
                    new Service { Name = "Painting", CategoryId = existingCategories["Trades & Installation"].Id, Price = 500.00m, Unit = "Job" },
                    new Service { Name = "Roof Repair", CategoryId = existingCategories["Trades & Installation"].Id, Price = 90.00m, Unit = "Hour" },
                    new Service { Name = "Security System Installation", CategoryId = existingCategories["Trades & Installation"].Id, Price = 120.00m, Unit = "Job" },

               
                    new Service { Name = "House Cleaning", CategoryId = existingCategories["Cleaning & Domestic"].Id, Price = 35.00m, Unit = "Hour" },
                    new Service { Name = "Gardening & Landscaping", CategoryId = existingCategories["Cleaning & Domestic"].Id, Price = 45.00m, Unit = "Hour" },
                    new Service { Name = "Pest Control", CategoryId = existingCategories["Cleaning & Domestic"].Id, Price = 150.00m, Unit = "Job" },

               
                    new Service { Name = "Home Appliance Repair", CategoryId = existingCategories["Repair & Technical"].Id, Price = 95.00m, Unit = "Hour" },
                    new Service { Name = "HVAC Installation & Repair", CategoryId = existingCategories["Repair & Technical"].Id, Price = 110.00m, Unit = "Hour" },

                 
                    new Service { Name = "Moving & Packing", CategoryId = existingCategories["Moving & Logistics"].Id, Price = 150.00m, Unit = "Hour" }
                };

                
                if (!serviceRepo.GetTableAsNoTracking().Any())
                {
                    foreach (var service in servicesToAdd)
                    {
                        await serviceRepo.AddAsync(service);
                    }
                    await serviceRepo.SaveChangesAsync();
                }
            }
        }
    }
}