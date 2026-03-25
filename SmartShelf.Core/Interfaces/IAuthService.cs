using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartShelf.Core.Entities;

namespace SmartShelf.Core.Interfaces
{
    public interface IAuthService
    {
        public Task<string> GenerateTokenAsync(User user);
    }
}
