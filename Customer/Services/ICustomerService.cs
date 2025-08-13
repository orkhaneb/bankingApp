using Customer.Models.DTOs;
using Customer.Models;

namespace Customer.Services
{
    public interface ICustomerService
    {
        Task<ApiResponse<CustomerResponseDto>> CreateAsync(int userId, CustomerCreateDto dto);
        Task<ApiResponse<CustomerResponseDto>> UpdateAsync(int id, int userId, CustomerUpdateDto dto);
        Task<ApiResponse<List<CustomerResponseDto>>> GetAllAsync();
        Task<ApiResponse<CustomerResponseDto>> GetByUserIdAsync(int userId);
        Task<ApiResponse<object>> DeleteAsync(int id, int userId);
        Task<ApiResponse<CustomerResponseDto>> UpdateBalanceAsync(int id, decimal newBalance);
    }
}
