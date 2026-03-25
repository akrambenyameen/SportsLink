using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Core.Entities
{

    public class Scout : User
    {
        public string CompanyName { get; set; }
        public string CompanyType { get; set; }

        // Navigation properties
        public ICollection<ScoutPlayer> ScoutPlayers { get; set; } // Watchlist
    }
}
