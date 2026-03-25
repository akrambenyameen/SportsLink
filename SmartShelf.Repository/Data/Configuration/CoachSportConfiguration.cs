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
    public class CoachSportConfiguration : IEntityTypeConfiguration<CoachSport>
    {
        public void Configure(EntityTypeBuilder<CoachSport> builder)
        {
            builder.HasKey(cs => new { cs.CoachId, cs.SportId });
            builder.HasOne(cs => cs.Coach).WithMany(c => c.CoachSports).HasForeignKey(cs => cs.CoachId);
            builder.HasOne(cs => cs.Sport).WithMany(s => s.CoachSports).HasForeignKey(cs => cs.SportId);
        }
    }
}
