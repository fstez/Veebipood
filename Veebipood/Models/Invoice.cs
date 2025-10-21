namespace Veebipood.Models
{
    public class Invoice
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } // kuupäev

        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public int PaymentStatusId { get; set; }
        public PaymentStatus? PaymentStatus { get; set; }

        public ICollection<InvoiceLine> Lines { get; set; } = new List<InvoiceLine>();

        public decimal TotalAmount { get; set; } // kogusumma (автоподсчёт)
    }
}
