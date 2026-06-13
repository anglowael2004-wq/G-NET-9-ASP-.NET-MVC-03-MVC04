using gym.dal.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.dal.Context
{
    public static class Identityseededdata
    {
        public static async Task seeddataidenity(RoleManager<IdentityRole> roleManager, UserManager<applicationuser> userManager, ILogger logger)
        {
            
            try
            {
                bool hasuser = await userManager.Users.AnyAsync();
                bool hasrole = await roleManager.Roles.AnyAsync();
                if (hasrole && hasuser) return;
                var roles = new List<IdentityRole>
            {
                new IdentityRole("Superidement"),
                new IdentityRole("admin")
            };
                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role.Name))
                    {
                        var result = await roleManager.CreateAsync(role);
                        if (!result.Succeeded)
                        {
                            logger.LogError("");
                        }
                    }
                }
                if (!hasuser)
                {
                    var mainadimn = new applicationuser()
                    {
                        FirstName = "anglo",
                        LastName = "wael",
                        Email = "anglowael@gmail.com",
                        UserName = "anglowael",
                        PhoneNumber = "01273427539"

                    };
                    await userManager.CreateAsync(mainadimn, "P@ssw0rd");
                    await userManager.AddToRoleAsync(mainadimn, "Superidement");
                    logger.LogInformation("seeding");


                }

            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
                throw;
            }

        }

    }
}
