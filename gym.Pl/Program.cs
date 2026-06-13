using gym.bll;
using gym.bll.Servers.Class;
using gym.bll.Servers.Interface;
using gym.dal.Dataseeding;
using gym.dal.Models;
using gym.dal.Repositoer.classs;
using gym.dal.Repositoer.Interface;
using gym.Pl.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace gym.Pl
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
        
            builder.Services.AddDbContext<Gymdpcontext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddScoped(typeof(Igenericrepositer<>), typeof(genericrepositer<>));
            builder.Services.AddScoped<Imemerserver, Memerserver>();
            builder.Services.AddScoped<IUnitofwork, Unitofwork>();
            builder.Services.AddScoped<Isessionrepositer, Sessionrepositer>();
            builder.Services.AddScoped<iPLANServers, PLanservers>();
            builder.Services.AddScoped<ITrainerService,TrainerService>();
            builder.Services.AddScoped<Isessionservice, Sessionservice>();
            builder.Services.AddAutoMapper(m => m.AddProfile(new Mappingprofile()));
            builder.Services.AddScoped<Iattchmentserver, attchmentserver>();
            builder.Services.AddIdentity<applicationuser,IdentityRole>();

            var app = builder.Build();
            await app.migrationandseeding();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
