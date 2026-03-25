using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Core.Entities
{

    public class CoachSport
    {
        public Guid CoachId { get; set; }
        public Guid SportId { get; set; }

        public Coach Coach { get; set; }
        public Sport Sport { get; set; }
    }
}
