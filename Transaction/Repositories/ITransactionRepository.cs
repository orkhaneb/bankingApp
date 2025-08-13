using Transaction.Models.Entities;

namespace Transaction.Repositories
{
    public interface ITransactionRepository
    {
        Task AddAsync(TransactionEntity transaction);
        Task<TransactionEntity?> GetByIdAsync(int id);
        Task<List<TransactionEntity>> GetAllAsync();
        Task<List<TransactionEntity>> GetByCustomerIdAsync(int customerId);
        Task UpdateAsync(TransactionEntity transaction);
    }
}
