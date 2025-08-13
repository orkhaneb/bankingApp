namespace Transaction.Models.DTOs
{
    public class RefundDto
    {
        public int PurchaseId { get; set; }
        public decimal Amount { get; set; }
    }
}
