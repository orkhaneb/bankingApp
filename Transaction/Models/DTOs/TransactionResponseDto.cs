using Transaction.Enums;

namespace Transaction.Models.DTOs
{
    public class TransactionResponseDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public decimal Commission { get; set; }
        public int? RefTransactionId { get; set; }
        public TransactionStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
