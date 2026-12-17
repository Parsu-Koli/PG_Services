using System.Text.Json.Serialization;

namespace Data_Access_Layer.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public int PgId { get; set; }
        public long Amount { get; set; } // in paise
        public string Method { get; set; } = ""; // UPI / card / netbanking / cash
        public string? GatewayOrderId { get; set; }
        public string? GatewayPaymentId { get; set; }
        public string Status { get; set; } = "pending"; // pending / completed / failed
        public DateTime? PaidAt { get; set; }
        public string? ReceiptUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [JsonIgnore] public Invoice? Invoice { get; set; }
        [JsonIgnore] public Pg? Pg { get; set; }
    }
}
