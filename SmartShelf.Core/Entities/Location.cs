using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Core.Entities
{
    public class Location
    {
        public Guid LocationId { get; set; }
        public Guid AcademyId { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }

        // Navigation properties
        public Academy Academy { get; set; }
        public ICollection<Schedule> Schedules { get; set; }
    }
}
