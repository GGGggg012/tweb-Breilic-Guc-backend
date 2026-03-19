using AutoMapper;
using eAviaSales.DataAccess.Context;
using eAviaSales.Domain.Entities;
using eAviaSales.Domain.Models;
using System.Security.Claims;

namespace eAviaSales.BusinessLayer.Core.UserActions
{
    public class UserActions
    {
        private readonly IMapper _mapper;

        public UserActions(IMapper mapper)
        {
            _mapper = mapper;
        }

        protected List<UserDto> GetAllUsers()
        {
            using var ctx = new UserContext();
            return _mapper.Map<List<UserDto>>(ctx.Users.Where(u => u.IsActive).ToList());
        }

        protected UserDto? GetUserById(int id)
        {
            using var ctx = new UserContext();
            var user = ctx.Users.FirstOrDefault(u => u.Id == id && u.IsActive);
            return user == null ? null : _mapper.Map<UserDto>(user);
        }

        protected UserDto? UpdateUser(int id, UserRegisterDto dto)
        {
            using var ctx = new UserContext();
            var user = ctx.Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return null;

            user.FirstName = dto.FirstName;
            user.Username = dto.Username;
            user.Phone = dto.Phone;
            ctx.SaveChanges();
            return _mapper.Map<UserDto>(user);
        }

        protected void ChangeUserPassword(ClaimsPrincipal principal, ChangePasswordDto dto)
        {
            var userId = ExtractUserId(principal);
            using var ctx = new UserContext();
            var user = ctx.Users.FirstOrDefault(u => u.Id == userId)
                ?? throw new InvalidOperationException("User not found");

            if (!user.CheckPassword(dto.OldPassword))
                throw new UnauthorizedAccessException("Wrong current password");

            user.SetPasswordHash(dto.NewPassword);
            ctx.SaveChanges();
        }

        protected bool DeleteUser(int id)
        {
            using var ctx = new UserContext();
            var user = ctx.Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return false;
            user.IsActive = false;
            ctx.SaveChanges();
            return true;
        }

        protected static int ExtractUserId(ClaimsPrincipal principal)
        {
            var value = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(value))
                throw new UnauthorizedAccessException("User identity not found in token");
            return int.Parse(value);
        }
    }
}