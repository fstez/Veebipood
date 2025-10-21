namespace Veebipood.Models
{
    public class Address
    {
        public int Id { get; set; }
        public string? Street { get; set; }  // tänav
        public string? House { get; set; }   // maja
        public string? City { get; set; }    // linn
        public string? PostalCode { get; set; } // postiindeks
    }
}
