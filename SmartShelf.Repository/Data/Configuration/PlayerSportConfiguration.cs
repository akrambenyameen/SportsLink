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
    public class PlayerSportConfiguration : IEntityTypeConfiguration<PlayerSport>
    {
        public void Configure(EntityTypeBuilder<PlayerSport> builder)
        {
            builder.HasKey(ps => new { ps.PlayerId, ps.SportId });
            builder.HasOne(ps => ps.Player).WithMany(p => p.PlayerSports).HasForeignKey(ps => ps.PlayerId).OnDelete(deleteBehavior: DeleteBehavior.NoAction); ;
            builder.HasOne(ps => ps.Sport).WithMany(s => s.PlayerSports).HasForeignKey(ps => ps.SportId).OnDelete(deleteBehavior: DeleteBehavior.NoAction); ;
        }
    }
}
