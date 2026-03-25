using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Core.Entities
{
    public class Academy : User
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string PriceRange { get; set; }
        public int SubscriptionPlan { get; set; } // Enum for subscription levels
        public bool IsFeatured { get; set; }

        // Navigation properties
        public ICollection<AcademySport> AcademySports { get; set; }
        public ICollection<Location> Locations { get; set; }
        public ICollection<Coach> Coaches { get; set; } // Coaches employed by this academy
        public ICollection<Schedule> Schedules { get; set; }
        public ICollection<JoinRequest> JoinRequests { get; set; }
        public ICollection<Membership> Memberships { get; set; }
    }
}
