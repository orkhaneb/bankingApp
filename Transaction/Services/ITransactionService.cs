using Transaction.Models.DTOs;
using Transaction.Models;

namespace Transaction.Services
{
    public interface ITransactionService
    {
        Task<ApiResponse<TransactionResponseDto>> TopUpAsync(TopUpDto dto, CancellationToken ct = default);
        Task<ApiResponse<TransactionResponseDto>> PurchaseAsync(PurchaseDto dto, CancellationToken ct = default);
        Task<ApiResponse<TransactionResponseDto>> RefundAsync(RefundDto dto, CancellationToken ct = default);
        Task<ApiResponse<List<TransactionResponseDto>>> GetMyTransactionsAsync(CancellationToken ct = default);

    }
}
