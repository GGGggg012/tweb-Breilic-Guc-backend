using eAviaSales.DataAccess.Context;
using eAviaSales.Domain.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace eAviaSales.BusinessLayer.Core.UserActions
{
    public class UserAuthActions
    {
        protected LoginResultDto Login(UserLoginDto dto, string jwtKey, string issuer, string audience)
        {
            using var ctx = new UserContext();
            var user = ctx.Users.FirstOrDefault(u => u.Email == dto.Email);
            if (user == null || !user.CheckPassword(dto.Password))
                throw new UnauthorizedAccessException("Invalid email or password");

            var token = GenerateJwt(user.Id, user.Email, user.Role, jwtKey, issuer, audience);

            return new LoginResultDto
            {
                Token = token,
                Role = user.Role,
                UserId = user.Id,
                Username = user.Username
            };
        }

        protected void Register(UserRegisterDto dto)
        {
            using var ctx = new UserContext();
            if (ctx.Users.Any(u => u.Email == dto.Email))
                throw new InvalidOperationException("Email already in use");

            var user = new Domain.Entities.UserData
            {
                FirstName = dto.FirstName,
                Username = dto.Username,
                Email = dto.Email,
                Phone = dto.Phone,
                RegisteredOn = DateTime.UtcNow
            };
            user.SetPasswordHash(dto.Password);
            ctx.Users.Add(user);
            ctx.SaveChanges();
        }

        private static string GenerateJwt(int id, string email, string role,
            string jwtKey, string issuer, string audience)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, id.ToString()),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role)
            };
            var token = new JwtSecurityToken(issuer, audience, claims,
                expires: DateTime.UtcNow.AddHours(2), signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
