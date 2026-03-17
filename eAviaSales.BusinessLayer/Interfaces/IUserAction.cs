using eAviaSales.Domain.Models;
using System.Security.Claims;

namespace eAviaSales.BusinessLayer.Interfaces
{
    public interface IUserAction
    {
        List<UserDto> GetAll();
        UserDto? GetById(int id);
        UserDto? Update(int id, UserRegisterDto dto);
        void ChangePassword(ClaimsPrincipal principal, ChangePasswordDto dto);
        bool Delete(int id);
    }
}
