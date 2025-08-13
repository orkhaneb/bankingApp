using Transaction.Enums;

namespace Transaction.Models.Entities
{
    public class TransactionEntity:Base
    {
        public int CustomerId { get; set; }
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public decimal? Commission { get; set; }
        public int? RefTransactionId { get; set; }
        public TransactionStatus Status { get; set; } = TransactionStatus.Success;
    }
}
