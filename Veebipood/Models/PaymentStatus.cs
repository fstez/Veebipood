namespace Veebipood.Models
{
    public class PaymentStatus
    {
        public int Id { get; set; }
        public bool IsPaid { get; set; } // makseseisund kahendväärtusena
        public DateTime? DueDate { get; set; } // maksmise tähtaeg
        public decimal? PaidAmount { get; set; }
        public DateTime? PaidDate { get; set; }
    }
}
