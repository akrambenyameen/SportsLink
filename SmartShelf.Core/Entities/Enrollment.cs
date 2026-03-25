using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Core.Entities
{
    public class Enrollment
    {
        public Guid EnrollmentId { get; set; }
        public Guid PlayerId { get; set; }
        public Guid ScheduleId { get; set; }
        public int Status { get; set; } // Enum: Active, Dropped
        public DateTime JoinedAt { get; set; }

        // Navigation properties
        public Player Player { get; set; }
        public Schedule Schedule { get; set; }
    }
}
