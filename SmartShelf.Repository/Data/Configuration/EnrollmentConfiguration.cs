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
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
           builder.HasKey(e => e.EnrollmentId);
           builder.Property(e => e.EnrollmentId).ValueGeneratedOnAdd();
           builder.HasOne(e => e.Player).WithMany(p => p.Enrollments).HasForeignKey(e => e.PlayerId).OnDelete(deleteBehavior: DeleteBehavior.NoAction);
            builder.HasOne(e => e.Schedule).WithMany(s => s.Enrollments).HasForeignKey(e => e.ScheduleId).OnDelete(deleteBehavior: DeleteBehavior.NoAction); ;
           builder.Property(e => e.JoinedAt).HasDefaultValueSql("GETUTCDATE()");
        }
    }
}
