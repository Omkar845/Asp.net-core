using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Security
{
    public class TokenHelper : ITokenHelper
    {
        private readonly SymmetricSecurityKey _key;
        private readonly string _issuer;
        private readonly string _audience;
        public TokenHelper(IConfiguration config)
        {
            var jwtSettings = config.GetSection("JwtSettings");

            var tokenKey = jwtSettings["TokenKey"];
            _issuer = jwtSettings["Issuer"] ?? throw new ArgumentNullException("Issuer is missing from configuration.");
            _audience = jwtSettings["Audience"] ?? throw new ArgumentNullException("Audience is missing from configuration.");

            if (string.IsNullOrEmpty(tokenKey) || tokenKey.Length < 32)
            {
                throw new ArgumentException("Token key must be at least 32 characters long and not null.");
            }

            _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenKey));
        }
        public string CreateToken(AppUserDto user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.DisplayName),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var cred = new SigningCredentials(_key, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(1),
                SigningCredentials = cred,
                Issuer = _issuer,
                Audience = _audience
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}
