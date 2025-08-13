using User.Models;
using User.Models.DTOs;
using User.Models.Entities;

namespace User.Services
{
    public interface IUserService
    {
        Task<ApiResponse<UserResponseDto>> RegisterAsync(UserRegisterDto dto);
        Task<ApiResponse<UserResponseDto>> LoginAsync(UserLoginDto dto);
        Task<ApiResponse<UserEntity>> GetByIdAsync(int id);

    }
}
