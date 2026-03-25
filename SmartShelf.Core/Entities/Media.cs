using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Core.Entities
{
    public class Media
    {
        public Guid MediaId { get; set; }
        public int OwnerType { get; set; } // Enum: Player, Academy, Coach
        public Guid OwnerId { get; set; }
        public int MediaType { get; set; } // Enum: Image, Video
        public string Url { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        // Note: Owner entity will be resolved dynamically based on OwnerType and OwnerId
    }

}
