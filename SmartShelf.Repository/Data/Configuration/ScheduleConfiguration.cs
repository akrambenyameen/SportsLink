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
    public class ScheduleConfiguration : IEntityTypeConfiguration<Schedule>
    {
        public void Configure(EntityTypeBuilder<Schedule> builder)
        {
            builder.HasKey(s => s.ScheduleId);
            builder.Property(s => s.ScheduleId).ValueGeneratedOnAdd();
            builder.HasOne(s => s.Academy).WithMany(a => a.Schedules).HasForeignKey(s => s.AcademyId).OnDelete(deleteBehavior: DeleteBehavior.NoAction);
            builder.HasOne(s => s.Sport).WithMany(sp => sp.Schedules).HasForeignKey(s => s.SportId).OnDelete(deleteBehavior: DeleteBehavior.Cascade);
            builder.HasOne(s => s.Coach).WithMany(c => c.Schedules).HasForeignKey(s => s.CoachId).IsRequired(false).OnDelete(deleteBehavior: DeleteBehavior.NoAction); ;
            builder.HasOne(s => s.Location).WithMany(l => l.Schedules).HasForeignKey(s => s.LocationId).OnDelete(deleteBehavior: DeleteBehavior.Cascade) ;
            builder.Property(s => s.StartTime).IsRequired();
            builder.Property(s => s.EndTime).IsRequired();
            builder.Property(s => s.Capacity).IsRequired();
        }   
    }
}
