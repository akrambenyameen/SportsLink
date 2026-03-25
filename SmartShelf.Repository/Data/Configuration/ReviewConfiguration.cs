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
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            // Review (Polymorphic-like)
           builder.HasKey(r => r.ReviewId);
           builder.Property(r => r.ReviewId).ValueGeneratedOnAdd();
           builder.HasOne(r => r.ReviewerUser).WithMany(u => u.Reviews).HasForeignKey(r => r.ReviewerUserId).OnDelete(deleteBehavior: DeleteBehavior.Restrict); ;
        }  
    }
}
