using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Core.Entities
{
    public class PlayerSport
    {
        public Guid PlayerId { get; set; }
        public Guid SportId { get; set; }

        public Player Player { get; set; }
        public Sport Sport { get; set; }
    }
}
