using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Core.Entities
{

    public class Membership
    {
        public Guid MembershipId { get; set; }
        public Guid PlayerId { get; set; }
        public Guid AcademyId { get; set; }
        public Guid SportId { get; set; }
        public DateTime StartDate { get; set; }
        public int Status { get; set; } // Enum: Active, Expired, Cancelled

        // Navigation properties
        public Player Player { get; set; }
        public Academy Academy { get; set; }
        public Sport Sport { get; set; }
    }
}
