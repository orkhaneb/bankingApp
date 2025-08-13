using Newtonsoft.Json;
using System.Net;
using Transaction.Caching;
using Transaction.Constants;
using Transaction.Enums;
using Transaction.Models;
using Transaction.Models.DTOs;
using Transaction.Models.Entities;
using Transaction.Repositories;

namespace Transaction.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _repo;
        private readonly HttpClient _http;
        private readonly ITransactionCache _cache;

        public TransactionService(ITransactionRepository repo, HttpClient httpClient, ITransactionCache cache)
        {
            _repo = repo;
            _http = httpClient;
            _cache = cache;
        }


        public async Task<ApiResponse<TransactionResponseDto>> TopUpAsync(TopUpDto dto, CancellationToken ct = default)
        {
            var customerRes = await GetCustomerAsync(ct);

            if (customerRes.ErrorCode.HasValue) return ApiResponse<TransactionResponseDto>.Fail(customerRes.Message!, customerRes.ErrorCode.Value);

            var customer = customerRes.Result!;
            var newBalance = customer.Balance + dto.Amount;

            var balanceRes = await UpdateCustomerBalanceAsync(customer.Id, newBalance, ct);
            if (balanceRes.ErrorCode.HasValue) return ApiResponse<TransactionResponseDto>.Fail(balanceRes.Message!, balanceRes.ErrorCode.Value);

            var entity = new TransactionEntity
            {
                CustomerId = customer.Id,
                Type = TransactionType.TopUp,
                Amount = dto.Amount,
                Status = TransactionStatus.Success
            };
            await _repo.AddAsync(entity);
           

            await _cache.ClearAsync(customer.Id, ct);
            var all = await _repo.GetByCustomerIdAsync(customer.Id);
            await _cache.WarmAsync(customer.Id, all.Select(Map), ct);


            return ApiResponse<TransactionResponseDto>.Ok(Map(entity), Messages.TopUpDone);
        }
        public async Task<ApiResponse<TransactionResponseDto>> PurchaseAsync(PurchaseDto dto, CancellationToken ct = default)
        {
            var customerRes = await GetCustomerAsync(ct);
            if (customerRes.ErrorCode.HasValue) return ApiResponse<TransactionResponseDto>.Fail(customerRes.Message!, customerRes.ErrorCode.Value);

            var customer = customerRes.Result!;


            var todayList = await _repo.GetByCustomerIdAsync(customer.Id);
            var dailyOutflow = todayList
                .Where(t => t.Type == TransactionType.Purchase && t.CreatedAt.Date == DateTime.UtcNow.Date)
                .Sum(t => t.Amount);

            decimal? commission = null;
            var afterThis = dailyOutflow + dto.Amount;
            if (afterThis > 500m)
            {
                var excess = afterThis - 500m;
                commission = Math.Round(excess * 0.01m, 2);
            }

            var totalDeduct = dto.Amount + (commission ?? 0m);
            if (customer.Balance < totalDeduct)
                return ApiResponse<TransactionResponseDto>.Fail(Messages.BalanceInsufficient, 400);

            var newBalance = customer.Balance - totalDeduct;

            var balRes = await UpdateCustomerBalanceAsync(customer.Id, newBalance, ct);
            if (balRes.ErrorCode.HasValue) return ApiResponse<TransactionResponseDto>.Fail(balRes.Message!, balRes.ErrorCode.Value);

            var entity = new TransactionEntity
            {
                CustomerId = customer.Id,
                Type = TransactionType.Purchase,
                Amount = dto.Amount,
                Commission = commission,
                Status = TransactionStatus.Success
            };
            await _repo.AddAsync(entity);

            
            await _cache.ClearAsync(customer.Id, ct);
            var all = await _repo.GetByCustomerIdAsync(customer.Id);
            await _cache.WarmAsync(customer.Id, all.Select(Map), ct);

            return ApiResponse<TransactionResponseDto>.Ok(Map(entity), Messages.PurchaseDone);
        }

        public async Task<ApiResponse<TransactionResponseDto>> RefundAsync(RefundDto dto, CancellationToken ct = default)
        {
            var customerRes = await GetCustomerAsync(ct);
            if (customerRes.ErrorCode.HasValue) return ApiResponse<TransactionResponseDto>.Fail(customerRes.Message!, customerRes.ErrorCode.Value);

            var customer = customerRes.Result!;
            var original = await _repo.GetByIdAsync(dto.PurchaseId);

            if (original is null || original.CustomerId != customer.Id || original.Type != TransactionType.Purchase)
                return ApiResponse<TransactionResponseDto>.Fail(Messages.RefundOnlyOwnPurchase, 400);

            if (dto.Amount > original.Amount)
                return ApiResponse<TransactionResponseDto>.Fail(Messages.RefundExceedsOriginal, 400);

            var newBalance = customer.Balance + dto.Amount;

            var balRes = await UpdateCustomerBalanceAsync(customer.Id, newBalance, ct);
            if (balRes.ErrorCode.HasValue) return ApiResponse<TransactionResponseDto>.Fail(balRes.Message!, balRes.ErrorCode.Value);

            var entity = new TransactionEntity
            {
                CustomerId = customer.Id,
                Type = TransactionType.Refund,
                Amount = dto.Amount,
                RefTransactionId = dto.PurchaseId,
                Status = TransactionStatus.Success
            };
            await _repo.AddAsync(entity);

            
            await _cache.ClearAsync(customer.Id, ct);
            var all = await _repo.GetByCustomerIdAsync(customer.Id);
            await _cache.WarmAsync(customer.Id, all.Select(Map), ct);

            return ApiResponse<TransactionResponseDto>.Ok(Map(entity), Messages.RefundDone);
        }

        public async Task<ApiResponse<List<TransactionResponseDto>>> GetMyTransactionsAsync(CancellationToken ct = default)
        {
            var customerRes = await GetCustomerAsync(ct);
            if (customerRes.ErrorCode.HasValue) return ApiResponse<List<TransactionResponseDto>>.Fail(customerRes.Message!, customerRes.ErrorCode.Value);

            var customerId = customerRes.Result.Id;

            var cached = await _cache.GetAllAsync(customerId, ct);

            if (cached.Count > 0)
                return ApiResponse<List<TransactionResponseDto>>.Ok(cached, Messages.TransactionsListed);

            var customer = customerRes.Result!;
            var list = await _repo.GetByCustomerIdAsync(customer.Id);

            var result = list.Select(Map).ToList();

            if (result.Count > 0)
                await _cache.WarmAsync(customerId, result, ct);


            return ApiResponse<List<TransactionResponseDto>>.Ok(result, Messages.TransactionsListed);
        }




        #region Customer
        private async Task<ApiResponse<CustomerInfoDto>> GetCustomerAsync(CancellationToken ct = default)
        {
           
            var resp = await _http.GetAsync("profile", ct);
    
            if (resp.StatusCode == HttpStatusCode.Unauthorized)
                return ApiResponse<CustomerInfoDto>.Fail(Messages.TokenError, 401);

            if (resp.StatusCode == HttpStatusCode.NotFound)
                return ApiResponse<CustomerInfoDto>.Fail(Messages.CustomerNotFound, 404);

            if (!resp.IsSuccessStatusCode)
                return ApiResponse<CustomerInfoDto>.Fail(Messages.CustomerCheckFailed, 400);

            var dto = await resp.Content.ReadFromJsonAsync <ApiResponse<CustomerInfoDto>>(cancellationToken: ct);
            if (dto is null)
                return ApiResponse<CustomerInfoDto>.Fail(Messages.CustomerReadFailed, 400);

            return dto;
        }

        private static TransactionResponseDto Map(TransactionEntity e) => new()
        {
            Id = e.Id,
            CustomerId = e.CustomerId,
            Type = e.Type,
            Amount = e.Amount,
            Commission = e.Commission ?? 0,
            RefTransactionId = e.RefTransactionId,
            Status = e.Status,
            CreatedAt = e.CreatedAt
        };

        private async Task<ApiResponse<object>> UpdateCustomerBalanceAsync(int customerId, decimal newBalance, CancellationToken ct = default)
        {
           
            var resp = await _http.PutAsJsonAsync($"{customerId}/balance", new { Balance = newBalance }, ct);

            if (resp.StatusCode == HttpStatusCode.Unauthorized)
                return ApiResponse<object>.Fail(Messages.TokenError, 401);

            if (!resp.IsSuccessStatusCode)
                return ApiResponse<object>.Fail(Messages.BalanceUpdateFailed, 400);

            return ApiResponse<object>.Ok(null);
        }

        #endregion

    }


}
