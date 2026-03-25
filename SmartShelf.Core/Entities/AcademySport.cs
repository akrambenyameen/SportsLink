using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Core.Entities
{
    public class AcademySport
    {
        public Guid AcademyId { get; set; }
        public Guid SportId { get; set; }

        public Academy Academy { get; set; }
        public Sport Sport { get; set; }
    }
}
