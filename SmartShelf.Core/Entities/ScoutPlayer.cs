using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Core.Entities
{
    public class ScoutPlayer
    {
        public Guid ScoutId { get; set; }
        public Guid PlayerId { get; set; }

        public Scout Scout { get; set; }
        public Player Player { get; set; }
    }
}
