using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartShelf.Core.Entities;

namespace SmartShelf.Repository.Data.Configuration
{
    public class LocationConfiguration : IEntityTypeConfiguration<Location>
    {
        public void Configure(EntityTypeBuilder<Location> builder)
        {
           builder.HasKey(l => l.LocationId);
           builder.Property(l => l.LocationId).ValueGeneratedOnAdd();
           builder.Property(l => l.Address).IsRequired().HasMaxLength(500);
           builder.Property(l => l.City).IsRequired().HasMaxLength(100);
           builder.HasOne(l => l.Academy).WithMany(a => a.Locations).HasForeignKey(l => l.AcademyId);
        }
    }
}
