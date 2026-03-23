using AutoMapper; // Добавьте это
using eAviaSales.BusinessLayer.Core.UserActions;
using eAviaSales.BusinessLayer.Interfaces;
using eAviaSales.Domain.Models;
using System.Security.Claims;

namespace eAviaSales.BusinessLayer.Functions
{
    public class UserFlow : UserActions, IUserAction
    {
        // Добавляем конструктор
        public UserFlow(IMapper mapper) : base(mapper) { }

        public List<UserDto> GetAll() => GetAllUsers();
        public UserDto? GetById(int id) => GetUserById(id);
        public UserDto? Update(int id, UserRegisterDto dto) => UpdateUser(id, dto);
        public void ChangePassword(ClaimsPrincipal principal, ChangePasswordDto dto) => ChangeUserPassword(principal, dto);
        public bool Delete(int id) => DeleteUser(id);
    }
}