using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartShelf.Core.Enums;

namespace SmartShelf.Core.Entities
{
    public abstract class User
    {
        public Guid UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string PasswordHash { get; set; }
        public UserRole Role { get; set; }
        public bool IsVerified { get; set; }
        public UserStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public ICollection<Review> Reviews { get; set; }
        public ICollection<Media> MediaItems { get; set; }
    }
}
