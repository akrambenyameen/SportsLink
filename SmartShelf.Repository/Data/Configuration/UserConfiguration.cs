using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartShelf.Core.Entities;
using SmartShelf.Core.Enums;

namespace SmartShelf.Repository.Data.Configuration
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
           builder
                .HasDiscriminator<UserRole>("UserType")
                .HasValue<Player>(UserRole.Player)
                .HasValue<Coach>(UserRole.Coach)
                .HasValue<Academy>(UserRole.Academy)
                .HasValue<Scout>(UserRole.Scout)
                .HasValue<User>(UserRole.Admin);
            builder.HasKey(u => u.UserId);
            builder.Property(u => u.UserId).ValueGeneratedOnAdd();
            builder.Property(u => u.Email).IsRequired().HasMaxLength(256);
            builder.HasIndex(u => u.Email).IsUnique();
            builder.Property(u => u.Phone).IsRequired().HasMaxLength(20);
            builder.HasIndex(u => u.Phone).IsUnique();
            builder.Property(u => u.PasswordHash).IsRequired();
            builder.Property(u => u.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        }

       
    }
}
