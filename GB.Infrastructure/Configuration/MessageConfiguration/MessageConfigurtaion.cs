using GB.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GB.Infrastructure.Configuration.MessageConfiguration
{
    public class MessageConfigurtaion : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder)
        {
            builder.ToTable("Messages");
            builder.HasKey(a => a.Id);
            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.Property<string>(x => x.MessageString)
                  .HasColumnType("nvarchar(255)");

            // One-Many Relationship with ApplicationUser
            // One ApplicationUser with Many Messages
            // every message is linked to only one ApplicationUser using foreign Key
            builder.HasOne(x => x.Sender)
                .WithMany(z => z.Messages)
                .HasForeignKey(x => x.SenderId);

            builder.HasOne(x => x.Reciever)
                .WithMany(z => z.Messages)
                .HasForeignKey(x => x.RecieverId);
        }
    }
}
