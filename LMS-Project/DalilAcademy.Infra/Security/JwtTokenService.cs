
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Security;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;

namespace DalilAcademy.Infra.Security
{
    public class JwtTokenService(IOptions<JwtSettings> options) : ITokenService
    {
        public (string Token, DateTime ExpireAt) GenerateToken(Users User)
        {
            var jwt = options.Value;
            var expireAt = DateTime.UtcNow.AddHours(jwt.ExpireInHours);

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = jwt.Issuer,
                Audience = jwt.Audience,
                Expires = expireAt,
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, User.Id.ToString()),
                    new Claim(ClaimTypes.Email, User.Email),
                    new Claim(ClaimTypes.Role, User.Role.ToString())
                }),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.key)),
                    SecurityAlgorithms.HmacSha256)
            };

            var token = new JsonWebTokenHandler().CreateToken(descriptor);

            return (token, expireAt);
        }
    }
}
