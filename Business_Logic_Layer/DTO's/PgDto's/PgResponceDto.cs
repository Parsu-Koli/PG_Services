namespace Business_Logic_Layer.DTO_s.PgDto_s
{
    public class PgResponceDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Pincode { get; set; }
        public int OwnerId { get; set; }
        public string OwnerName { get; set; }
        public int RentDueDay { get; set; }
        public decimal ElectricityRatePerUnit { get; set; }
        public decimal? LateFeePerDay { get; set; }
        public string? ContactPhone { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
