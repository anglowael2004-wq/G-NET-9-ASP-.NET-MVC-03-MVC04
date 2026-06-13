using gym.dal.Models;
using gym.Pl.fluntconifgurations;
using gym.Pl.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace gym.Pl.Context
{
    public class Gymdpcontext: IdentityDbContext<applicationuser>
    {
        public Gymdpcontext(DbContextOptions<Gymdpcontext> options) : base(options)
        {
           
        } 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
          base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
            public DbSet<Plan> Plans { get; set; }
        public DbSet<Trianer> Trianers { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Category> categories { get; set; }
        public DbSet<Healtyrecord> heals { get; set; }
        public DbSet<MeberShip> mebers { get; set; }
        public DbSet<Booking> bookings { get; set; }
        public DbContextOptions<Gymdpcontext> Options { get; }
       
    }
}
