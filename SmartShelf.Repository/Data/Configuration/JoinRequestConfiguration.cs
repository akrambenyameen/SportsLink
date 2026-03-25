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
    public class JoinRequestConfiguration : IEntityTypeConfiguration<JoinRequest>
    {
        public void Configure(EntityTypeBuilder<JoinRequest> builder)
        {
            builder.HasOne(jr => jr.Player)
     .WithMany(p => p.JoinRequests)
     .HasForeignKey(jr => jr.PlayerId)
     .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(jr => jr.Academy)
                .WithMany(a => a.JoinRequests)
                .HasForeignKey(jr => jr.AcademyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(jr => jr.Sport)
                .WithMany()
                .HasForeignKey(jr => jr.SportId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(jr => jr.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        }
    }
}
