using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SmartShelf.Core.Entities;
using SmartShelf.Core.Interfaces;

namespace SmartShelf.Service
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration configuration;

        public AuthService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public async Task<string> GenerateTokenAsync(User user)
        {
            //assign token Claims
            var claims = new Claim[]
            {
                new Claim(ClaimTypes.Name,user.Name),
                new Claim(ClaimTypes.Email,user.Email),
                new Claim(ClaimTypes.Role,user.Role.ToString()),
                new Claim(ClaimTypes.NameIdentifier,user.UserId.ToString())
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:SecurityKey"]));
            var Cardentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken
                (
                issuer: configuration["JWT:issuer"],
                audience: configuration["JWT:audience"],
                claims: claims,
                signingCredentials: Cardentials,
                expires: DateTime.UtcNow.AddDays(1)

                );
            return new JwtSecurityTokenHandler().WriteToken(token);
            
        }
    }
}
