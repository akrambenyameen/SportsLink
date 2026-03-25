using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Core.Entities
{
    public class Coach : User
    {
        public int ExperienceYears { get; set; }
        public string Bio { get; set; }

        // Optional: A coach can be associated with one primary academy
        public Guid? AcademyId { get; set; }
        public Academy Academy { get; set; }

        // Navigation properties
        public ICollection<CoachSport> CoachSports { get; set; }
        public ICollection<Schedule> Schedules { get; set; } // Schedules taught by this coach
    }

}
