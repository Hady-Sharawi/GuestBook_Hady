using GB.Core.Domain;
using GB.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GB.Infrastructure.Initializer
{
    public static class Initializer
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ApplicationUser>().HasData(
            new ApplicationUser 
            { 
                Id = 1,
                FullName = "SuperAdmin",
                DateAdded = DateTime.Now,
                IsDeleted = false 
            });

            var hasher = new PasswordHasher<IdentityUser>();
            string appUserGuid = Guid.NewGuid().ToString();

            modelBuilder.Entity<ExtendedUser>().HasData(
                new ExtendedUser
                {
                    Id = appUserGuid,
                    UserName = "SuperAdmin",
                    NormalizedUserName = "SUPERADMIN",
                    Email = "superadmin@guestbook.com",
                    PasswordHash = hasher.HashPassword(null, "SuperAdmin"),
                    ApplicationUserId = 1,
                });

            // create 3 roles one for super admin, one for normal admin and one for normal user
            
            // *** this role guid is reserved for super admin only
            string roleGuid = Guid.NewGuid().ToString();
            // ***
            modelBuilder.Entity<IdentityRole>().HasData(
                new IdentityRole { Id = roleGuid, Name = "SuperAdmin", NormalizedName = "SUPERADMIN" },
                new IdentityRole { Id = Guid.NewGuid().ToString(), Name = "Admin", NormalizedName = "ADMIN" },
                new IdentityRole { Id = Guid.NewGuid().ToString(), Name = "GuestBookUser", NormalizedName = "GUESTBOOKUSER" }
            );

            // Relation between User and its role in aspNet roles
            modelBuilder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string>
                {
                    RoleId = roleGuid,
                    UserId = appUserGuid
                }
            );
        }
    }
}
