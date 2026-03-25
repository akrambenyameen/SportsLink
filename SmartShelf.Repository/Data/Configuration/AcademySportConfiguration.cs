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
    public class AcademySportConfiguration : IEntityTypeConfiguration<AcademySport>
    {
        public void Configure(EntityTypeBuilder<AcademySport> builder)
        {

           builder.HasKey(acs => new { acs.AcademyId, acs.SportId });
           builder.HasOne(acs => acs.Academy).WithMany(a => a.AcademySports).HasForeignKey(acs => acs.AcademyId);
           builder.HasOne(acs => acs.Sport).WithMany(s => s.AcademySports).HasForeignKey(acs => acs.SportId);
        }
    }
}
