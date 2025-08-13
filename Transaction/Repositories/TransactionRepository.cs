using Transaction.Data;
using Transaction.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Transaction.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly TransactionDbContext _context;

        public TransactionRepository(TransactionDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(TransactionEntity transaction)
        {
            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();
        }

        public async Task<TransactionEntity?> GetByIdAsync(int id)
        {
            return await _context.Transactions
                .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);
        }

        public async Task<List<TransactionEntity>> GetAllAsync()
        {
            return await _context.Transactions
                .Where(t => !t.IsDeleted)
                .ToListAsync();
        }

        public async Task<List<TransactionEntity>> GetByCustomerIdAsync(int customerId)
        {
            return await _context.Transactions
                .Where(t => t.CustomerId == customerId && !t.IsDeleted)
                .ToListAsync();
        }

        public async Task UpdateAsync(TransactionEntity transaction)
        {
            _context.Transactions.Update(transaction);
            await _context.SaveChangesAsync();
        }
    }
}
