using Microsoft.EntityFrameworkCore;
using Transaction.Models.Entities;

namespace Transaction.Data
{
    public class TransactionDbContext:DbContext
    {
        public TransactionDbContext(DbContextOptions<TransactionDbContext> options): base(options)
        {
        }

        public DbSet<TransactionEntity> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<TransactionEntity>()
                .Property(t => t.Type)
                .HasConversion<int>();

            modelBuilder.Entity<TransactionEntity>()
                .Property(t => t.Status)
                .HasConversion<int>();

            base.OnModelCreating(modelBuilder);
        }
    }
}
