using Customer.Constants;
using Customer.Models;
using Customer.Models.DTOs;
using Customer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Customer.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/customer")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _service;
        public CustomerController(ICustomerService service) => _service = service;



        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CustomerCreateDto dto)
        {
            var userId = GetUserId();
            if (userId <= 0)
                return StatusCode(401, ApiResponse<object>.Fail(Messages.TokenError, 401));


            var result = await _service.CreateAsync(userId, dto);
            return StatusCode(result.ErrorCode ?? 200, result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CustomerUpdateDto dto)
        {
            var userId = GetUserId();
            if (userId <= 0)
                return StatusCode(401, ApiResponse<object>.Fail(Messages.TokenError, 401));

            var result = await _service.UpdateAsync(id, userId, dto);
            return StatusCode(result.ErrorCode ?? 200, result);
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetMine()
        {
            var userId = GetUserId();
            if (userId <= 0)
                return StatusCode(401, ApiResponse<object>.Fail(Messages.TokenError, 401));

            var result = await _service.GetByUserIdAsync(userId);
            return StatusCode(result.ErrorCode ?? 200, result);
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return StatusCode(result.ErrorCode ?? 200, result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserId();
            if (userId <= 0)
                return StatusCode(401, ApiResponse<object>.Fail(Messages.TokenError, 401));

            var result = await _service.DeleteAsync(id, userId);
            return StatusCode(result.ErrorCode ?? 200, result);
        }

        [HttpPut("{id:int}/balance")]
        public async Task<IActionResult> UpdateBalance(int id, [FromBody] BalanceUpdateDto dto)
        {
            var result = await _service.UpdateBalanceAsync(id, dto.Balance);
            return StatusCode(result.ErrorCode ?? 200, result);
        }



        private int GetUserId()
        {
            var uid = User.FindFirst("userId")?.Value;
            return int.TryParse(uid, out var id) ? id : 0;
        }
    }
}
