using Library.Core.Identity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Repository.Data.Identity
{
    public class AppIdentityDbContextSeed
    {
        public static async Task SeedUserAsync(UserManager<AppUser> userManager)
        {
            if (!userManager.Users.Any())
            {
                var User = new AppUser()
                {
                    DisplayName = "Alaa mamdouh",
                    Email = "alaamamdouh@gmail.com",
                    UserName = "alaamamdouh",
                    PhoneNumber = "011537375555"
                };
                await userManager.CreateAsync(User, "Pa$$w0rd");
            }


        }
    }
}
