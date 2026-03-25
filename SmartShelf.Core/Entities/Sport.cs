using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Core.Entities
{
    public class Sport
    {
        public Guid SportId { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }

        // Navigation properties for many-to-many relationships
        public ICollection<PlayerSport> PlayerSports { get; set; }
        public ICollection<CoachSport> CoachSports { get; set; }
        public ICollection<AcademySport> AcademySports { get; set; }
        public ICollection<Schedule> Schedules { get; set; }
    }

}
