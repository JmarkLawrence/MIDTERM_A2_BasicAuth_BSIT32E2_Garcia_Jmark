using Microsoft.EntityFrameworkCore;
using MIDTERM_A2_BasicAuth_BSIT32E2_Ga_RonanJustine.Models;
using System.Collections.Generic;
using System.Reflection.Emit;


namespace MIDTERM_A2_BasicAuth_BSIT32E2_Ga_RonanJustine.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // default user
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "admin", Password = "123", Role = "Admin" }
            );
        }
    }
}
