using HSP.DAL.Model.IdentityModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HSP.DAL.Helper
{
    public static class IdentitySeeder
    {
        public async static Task AddRoles(RoleManager<IdentityRole> roleManager)
        {
            if (!roleManager.Roles.Any())
            {
                List<IdentityRole> roles = new List<IdentityRole>()
                {
                    new IdentityRole("Customer"),
                    new IdentityRole("ServiceProvider"),
                    new IdentityRole("Admin")
                };
                foreach (var role in roles)
                {
                    await roleManager.CreateAsync(role);

                }
            }

        }
        public static  async Task AddAdmin(UserManager<ApplicationUser> userManager)
        {
            if (!userManager.Users.Any())
            {
                var admin = new Admin()
                {
                    Email = "admin@gmail.com",
                    UserName = "AdminAdmin",
                    PhoneNumber = "+963936769321",
                    IsActive = true,
                    EmailConfirmed = true,

                };
                var resultofCreatingAdmin = await userManager.CreateAsync(admin,"Suarez.123");
                if (resultofCreatingAdmin.Succeeded)
                {
                  var resultofAssignRole= await  userManager.AddToRoleAsync(admin, "Admin");
                    if (resultofAssignRole.Succeeded)
                    {
                        Console.WriteLine("Successfully Add admin");
                    }
                }

            }
        }
    }
}
