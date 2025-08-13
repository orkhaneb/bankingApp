using Transaction.Models.DTOs;

namespace Transaction.Caching
{
    public interface ITransactionCache
    {
        Task<List<TransactionResponseDto>> GetAllAsync(int customerId, CancellationToken ct = default);
        Task WarmAsync(int customerId, IEnumerable<TransactionResponseDto> txs, CancellationToken ct = default);
        Task ClearAsync(int customerId, CancellationToken ct = default);

    }
}
