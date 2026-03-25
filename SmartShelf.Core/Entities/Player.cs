using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Core.Entities
{
    public class Player : User
    {
        public DateTime DateOfBirth { get; set; }
        public int Gender { get; set; } // Enum: Male, Female
        public decimal? Height { get; set; } // In cm
        public decimal? Weight { get; set; } // In kg
        public string Bio { get; set; }

        // Navigation properties
        public ICollection<PlayerSport> PlayerSports { get; set; }
        public ICollection<JoinRequest> JoinRequests { get; set; }
        public ICollection<Membership> Memberships { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }
    }

}
