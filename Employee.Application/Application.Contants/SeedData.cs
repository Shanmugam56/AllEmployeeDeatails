using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Application.Application.Contants
{
    public class SeedData
    {
        public static async Task SeedRole(IServiceProvider serviceProvider)
        {
            var scop = serviceProvider.CreateScope();
            var rolemanager = scop.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var roles = new List<IdentityRole>
            {
                new IdentityRole { Name = CustomRole.MasterAdmin, NormalizedName = CustomRole.MasterAdmin },
                new IdentityRole { Name = CustomRole.Admin, NormalizedName = CustomRole.Admin },
                new IdentityRole { Name = CustomRole.Customer, NormalizedName = CustomRole.Customer },
            };
            foreach (var role in roles)
            {
                if(!await rolemanager.RoleExistsAsync(role.Name))
                {
                    await rolemanager.CreateAsync(role);
                }
            }


        }
    }
}
