using gym.dal.Context;
using gym.dal.Dataseeding;
using gym.dal.Models;
using gym.Pl.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace gym.Pl
{
    public static class programextiant
    {
        public static async Task migrationandseeding(this WebApplication app)
        {
            using var scop = app.Services.CreateScope();
            var dbcontext = scop.ServiceProvider.GetRequiredService<Gymdpcontext>();
            var userManager = scop.ServiceProvider.GetRequiredService<UserManager<applicationuser>>();
            var roleManager = scop.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var logger = scop.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var pinding = await dbcontext.Database.GetPendingMigrationsAsync();
            if (pinding.Any())
            {
                await dbcontext.Database.MigrateAsync();
            }
            var planseeded = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GYmdataseeding.seedingasyan(dbcontext, logger, planseeded);
            await Identityseededdata.seeddataidenity(roleManager, userManager, logger);
        }

    }
}
