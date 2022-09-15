using GB.Core.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GB.Infrastructure.Configuration.ApplicationUserConfiguration
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.ToTable("ApplicationUsers");
            builder.HasKey(a => a.Id);
            builder.Property(x=>x.Id)
                .ValueGeneratedOnAdd();

            builder.Property<string>(x => x.FullName)
                  .HasColumnType("nvarchar(255)");

            builder.Property<bool>(x => x.IsDeleted)
                  .HasDefaultValue(false);

            // relation with messages table
            // each user has many messages
            builder.HasMany(x => x.Messages);
        }
    }
}
