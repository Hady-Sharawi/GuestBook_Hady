using Microsoft.EntityFrameworkCore;
using GB.Infrastructure;
using GB.Infrastructure.Configuration.ApplicationUserConfiguration;
using GB.Infrastructure.Initializer;
using GB.Infrastructure.Configuration.MessageConfiguration;
using GB.Core.Models;
using GB.Infrastructure.Configuration.AccountConfiguration;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using GB.Infrastructure.Identity;

namespace GB.Infrastructure
{
    public class GuestBookDbContext : IdentityDbContext<ExtendedUser>
    {
        public GuestBookDbContext(DbContextOptions<GuestBookDbContext> options) : base(options)
        {

        }

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Account> Accounts { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seperated fluent api configurations in different folders
            // for code clarity and maintainability 
            modelBuilder.ApplyConfiguration(new ApplicationUserConfiguration());
            modelBuilder.ApplyConfiguration(new MessageConfigurtaion());
            modelBuilder.ApplyConfiguration(new AccountConfiguration());

            // Initialize first database seed for creating super admin user and roles
            modelBuilder.Seed();
        }

        public static GuestBookDbContext Create(DbContextOptions<GuestBookDbContext> options)
        {
            return new GuestBookDbContext(options);
        }
    }
}