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
    public class ScoutPlayerConfiguration : IEntityTypeConfiguration<ScoutPlayer>
    {
        public void Configure(EntityTypeBuilder<ScoutPlayer> builder)
        {

           builder.HasKey(sp => new { sp.ScoutId, sp.PlayerId });
           builder.HasOne(sp => sp.Scout).WithMany(s => s.ScoutPlayers).HasForeignKey(sp => sp.ScoutId).OnDelete(deleteBehavior: DeleteBehavior.Restrict); ;
           builder.HasOne(sp => sp.Player).WithMany().HasForeignKey(sp => sp.PlayerId).OnDelete(deleteBehavior: DeleteBehavior.Restrict); 
        }
    }
}
