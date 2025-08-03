using Employee.Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Infrastructure.Common
{
    public static class ExtensionMethod
    {
        public static async Task<string> GetCurrentUserId(UserManager<IdentityUser> _userManager, IHttpContextAccessor _contextAccessor)
        {
            var userId = _contextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) {
                var user = await _userManager.GetUserAsync(_contextAccessor.HttpContext.User);
                userId = user?.Id;

                    }
            return userId;

        }
        public static async void SaveCommonFileds(this ApplicationDbContext dbContext, UserManager<IdentityUser> _userManager, IHttpContextAccessor _contextAccessor)
        {
            var userId=await GetCurrentUserId(_userManager, _contextAccessor);
            IEnumerable<BaseModel> insertEntites = dbContext.ChangeTracker.Entries().
                Where(x => x.State == EntityState.Added).Select(x => x.Entity).OfType<BaseModel>();

            IEnumerable<BaseModel> UpdateEntites = dbContext.ChangeTracker.Entries().
                Where(x => x.State == EntityState.Modified).Select(x => x.Entity).OfType<BaseModel>();

            foreach (var item in insertEntites)
            {
                item.CreatedOn = DateTime.UtcNow;
                item.CreatedBy=userId;
                item.ModifitedOn= DateTime.UtcNow;
            }
            foreach (var item in UpdateEntites)
            {
             
                item.ModifitedBy = userId;
                item.ModifitedOn = DateTime.UtcNow;
            }
        }
    }
}
