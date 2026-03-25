using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Core.Entities
{
    public class Review
    {
        public Guid ReviewId { get; set; }
        public Guid ReviewerUserId { get; set; }
        public int TargetType { get; set; } // Enum: Academy, Coach
        public Guid TargetId { get; set; }
        public int Rating { get; set; } // 1 to 5
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public User ReviewerUser { get; set; }
        // Note: Target entity will be resolved dynamically based on TargetType and TargetId
    }
}
