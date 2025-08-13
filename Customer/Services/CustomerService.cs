using System.Net;
using Customer.Constants;
using Customer.Models;
using Customer.Models.DTOs;
using Customer.Models.Entities;
using Customer.Repositories;

namespace Customer.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repo;
        private readonly HttpClient _http;

        public CustomerService(ICustomerRepository repo, HttpClient http)
        {
            _repo = repo;
            _http = http;
        }

        private static CustomerResponseDto Map(CustomerEntity x) => new()
        {
            Id = x.Id,
            Name = x.Name,
            Surname = x.Surname,
            BirthDate = x.BirthDate,
            PhoneNumber = x.PhoneNumber,
            Balance = x.Balance
        };

        public async Task<ApiResponse<CustomerResponseDto>> CreateAsync(int userId, CustomerCreateDto dto)
        {
            var resp = await _http.GetAsync($"{userId}");
            if (resp.StatusCode == HttpStatusCode.NotFound)
                return ApiResponse<CustomerResponseDto>.Fail(Messages.UserNotFound, 400);
            if (resp.StatusCode == HttpStatusCode.Unauthorized)
                return ApiResponse<CustomerResponseDto>.Fail(Messages.TokenError, 401);
            if (!resp.IsSuccessStatusCode)
                return ApiResponse<CustomerResponseDto>.Fail(Messages.UserCheckFailed, 400);

            var exists = await _repo.GetByUserIdAsync(userId);
            if (exists is not null && !exists.IsDeleted)
                return ApiResponse<CustomerResponseDto>.Fail(Messages.CustomerAlreadyExists, 400);

            var entity = new CustomerEntity
            {
                UserId = userId,
                Name = dto.Name,
                Surname = dto.Surname,
                BirthDate = dto.BirthDate,
                PhoneNumber = dto.PhoneNumber,
                Balance = 50
            };

            await _repo.AddAsync(entity);
            return ApiResponse<CustomerResponseDto>.Ok(Map(entity), Messages.CustomerCreated);
        }

        public async Task<ApiResponse<CustomerResponseDto>> UpdateAsync(int id, int userId, CustomerUpdateDto dto)
        {
            var c = await _repo.GetByIdAsync(id);
            if (c is null || c.IsDeleted)
                return ApiResponse<CustomerResponseDto>.Fail(Messages.CustomerNotFound, 400);
            if (c.UserId != userId)
                return ApiResponse<CustomerResponseDto>.Fail(Messages.NoPermission, 401);

            c.Name = dto.Name;
            c.Surname = dto.Surname;
            c.PhoneNumber = dto.PhoneNumber;
            c.BirthDate = dto.BirthDate;

            await _repo.UpdateAsync(c);
            return ApiResponse<CustomerResponseDto>.Ok(Map(c), Messages.CustomerUpdated);
        }

        public async Task<ApiResponse<List<CustomerResponseDto>>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return ApiResponse<List<CustomerResponseDto>>.Ok(list.Select(Map).ToList());
        }

        public async Task<ApiResponse<CustomerResponseDto>> GetByUserIdAsync(int userId)
        {
            var c = await _repo.GetByUserIdAsync(userId);
            if (c is null || c.IsDeleted)
                return ApiResponse<CustomerResponseDto>.Fail(Messages.CustomerNotFound, 400);
            var dto = Map(c);
            return ApiResponse<CustomerResponseDto>.Ok(Map(c));
        }

        public async Task<ApiResponse<object>> DeleteAsync(int id, int userId)
        {
            var c = await _repo.GetByIdAsync(id);
            if (c is null || c.IsDeleted)
                return ApiResponse<object>.Fail(Messages.CustomerNotFound, 400);
            if (c.UserId != userId)
                return ApiResponse<object>.Fail(Messages.NoPermission, 401);

            c.IsDeleted = true;
            await _repo.UpdateAsync(c);
            return ApiResponse<object>.Ok(null, Messages.CustomerDeleted);
        }

        public async Task<ApiResponse<CustomerResponseDto>> UpdateBalanceAsync(int id, decimal newBalance)
        {
            if (newBalance < 0)
                return ApiResponse<CustomerResponseDto>.Fail(Messages.NegativeBalance, 400);

            var c = await _repo.GetByIdAsync(id);
            if (c is null || c.IsDeleted)
                return ApiResponse<CustomerResponseDto>.Fail(Messages.CustomerNotFound, 400);

            c.Balance = newBalance;
            await _repo.UpdateAsync(c);
            return ApiResponse<CustomerResponseDto>.Ok(Map(c), "Balans yeniləndi.");
        }
    }
}
