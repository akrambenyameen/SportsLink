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
    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
           builder.HasKey(m => m.MembershipId);
           builder.Property(m => m.MembershipId).ValueGeneratedOnAdd();
           builder.HasOne(m => m.Player).WithMany(p => p.Memberships).HasForeignKey(m => m.PlayerId).OnDelete(deleteBehavior:DeleteBehavior.Restrict);
           builder.HasOne(m => m.Academy).WithMany(a => a.Memberships).HasForeignKey(m => m.AcademyId).OnDelete(deleteBehavior: DeleteBehavior.Restrict);
            builder.HasOne(m => m.Sport).WithMany().HasForeignKey(m => m.SportId).OnDelete(deleteBehavior: DeleteBehavior.Cascade);
            builder.Property(m => m.StartDate).HasDefaultValueSql("GETUTCDATE()");
        }
    }
}
