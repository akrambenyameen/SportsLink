using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Core.Entities
{
    public class Schedule
    {
        public Guid ScheduleId { get; set; }
        public Guid AcademyId { get; set; }
        public Guid SportId { get; set; }
        public Guid? CoachId { get; set; } // Nullable if coach is not always assigned
        public Guid LocationId { get; set; }
        public int DayOfWeek { get; set; } // 0-6 for Sunday-Saturday
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int Capacity { get; set; }
        public int Level { get; set; } // Enum: Beginner, Intermediate, Advanced
        public int Gender { get; set; } // Enum: Male, Female, Mixed
        public int AgeFrom { get; set; }
        public int AgeTo { get; set; }
        public int Status { get; set; } // Enum: Active, Cancelled

        // Navigation properties
        public Academy Academy { get; set; }
        public Sport Sport { get; set; }
        public Coach Coach { get; set; }
        public Location Location { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }
    }
}
