using GB.Core.Domain;
using Microsoft.EntityFrameworkCore;
using GB.Infrastructure;
using GB.Infrastructure.Configuration.ApplicationUserConfiguration;
using GB.Infrastructure.Initializer;
using GB.Infrastructure.Configuration.MessageConfiguration;

namespace GB.Infrastructure
{
    public class GuestBookDbContext : DbContext
    {
        public GuestBookDbContext(DbContextOptions<GuestBookDbContext> options) : base(options)
        {

        }

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<Message> Messages { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seperated fluent api configurations in different folders
            // for code clarity and maintainability 
            modelBuilder.ApplyConfiguration(new ApplicationUserConfiguration());
            modelBuilder.ApplyConfiguration(new MessageConfigurtaion());

            // Initialize first database seed for creating super admin user and roles
            modelBuilder.Seed();
        }

        public static GuestBookDbContext Create(DbContextOptions<GuestBookDbContext> options)
        {
            return new GuestBookDbContext(options);
        }
    }
}