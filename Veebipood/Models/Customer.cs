namespace Veebipood.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public int? ContactInfoId { get; set; }
        public ContactInfo? ContactInfo { get; set; }
        public int? AddressId { get; set; }
        public Address? Address { get; set; }

        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}
