using ECommerce.Application.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ECommerce.Infrastructure.Services
{
    internal class TokenService : ITokenService
    {
        private readonly JWTSettings _jwtSettings;

        public TokenService(IOptions<JWTSettings> jwtOptions)
        {
            _jwtSettings = jwtOptions.Value; 
        }

        public string CreateToken(string userId, string email, string username, IReadOnlyList<string> roles)
        {
            

            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier , userId),
                new Claim(ClaimTypes.Email , email),
                new Claim(ClaimTypes.Name,username)
            };

            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));





            var secretKey = _jwtSettings.SecretKey;

            if (string.IsNullOrEmpty(secretKey)) 
            {
                throw new InvalidOperationException("JWT is missing.");
            }

            if (secretKey.Length < 32)
            {
                throw new InvalidOperationException("JWT is too short.");
            }


            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

            var credentials = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                signingCredentials: credentials,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes));
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        


    }

    public class JWTSettings
    {
        public string SecretKey { get; set; } = default!;
        public string Issuer { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public int ExpirationMinutes { get; set; }

    }
}
