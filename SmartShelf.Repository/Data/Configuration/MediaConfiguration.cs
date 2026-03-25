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
    public class MediaConfiguration : IEntityTypeConfiguration<Media>
    {
        public void Configure(EntityTypeBuilder<Media> builder)
        {
          builder.HasKey(m => m.MediaId);
          builder.Property(m => m.MediaId).ValueGeneratedOnAdd();
          builder.Property(m => m.Url).IsRequired();
          builder.Property(m => m.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        }
    }
}
