using User.Constants;
using User.Helper;
using User.Models;
using User.Models.DTOs;
using User.Models.Entities;
using User.Repositories;

namespace User.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly JwtTokenGenerator _jwtGenerator;

        public UserService(JwtTokenGenerator jwtGenerator, IUserRepository userRepository)
        {
            _jwtGenerator = jwtGenerator;
            _repository = userRepository;
        }


        public async Task<ApiResponse<UserResponseDto>> RegisterAsync(UserRegisterDto dto)
        {
            var existingUser = await _repository.GetByEmailAsync(dto.Email);
            if (existingUser != null)
                return ApiResponse<UserResponseDto>.Fail(Messages.DuplicateEmail, 400);

            var hashedPassword = PasswordHasher.Hash(dto.PasswordHash);

            var user = new UserEntity
            {
                Email = dto.Email,
                PasswordHash = hashedPassword
            };

            await _repository.AddAsync(user);

            var result = new UserResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                Token = _jwtGenerator.GenerateToken(user)
            };

            return ApiResponse<UserResponseDto>.Ok(result, Messages.RegistrationSuccess);
        }



        public async Task<ApiResponse<UserResponseDto>> LoginAsync(UserLoginDto dto)
        {
            var user = await _repository.GetByEmailAsync(dto.Email);
            if (user == null || !PasswordHasher.Verify(dto.PasswordHash, user.PasswordHash))
                return ApiResponse<UserResponseDto>.Fail(Messages.InvalidCredentials, 401);

            var result = new UserResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                Token = _jwtGenerator.GenerateToken(user)
            };

            return ApiResponse<UserResponseDto>.Ok(result, Messages.LoginSuccess);
        }



        public async Task<ApiResponse<UserEntity>> GetByIdAsync(int id)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null)
                return ApiResponse<UserEntity>.Fail(Messages.UserNotFound, 400);

            return ApiResponse<UserEntity>.Ok(user);
        }


    }
}
