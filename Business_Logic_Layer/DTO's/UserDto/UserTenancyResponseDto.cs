namespace Business_Logic_Layer.DTO_s
{
    /// <summary>
    /// DTO for user's tenancy information
    /// </summary>
    public class UserTenancyResponseDto
    {
        /// <summary>
        /// Tenancy ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// PG ID
        /// </summary>
        public int PgId { get; set; }

        /// <summary>
        /// PG name
        /// </summary>
        public string PgName { get; set; } = "";

        /// <summary>
        /// Room number
        /// </summary>
        public int RoomNo { get; set; }

        /// <summary>
        /// Bed label/identifier
        /// </summary>
        public string BedLabel { get; set; } = "";

        /// <summary>
        /// Monthly rent amount (in rupees)
        /// </summary>
        public decimal Rent { get; set; }

        /// <summary>
        /// Move in date
        /// </summary>
        public DateTime MoveInDate { get; set; }

        /// <summary>
        /// Move out date (if ended)
        /// </summary>
        public DateTime? MoveOutDate { get; set; }

        /// <summary>
        /// Tenancy status (Active, Ended, Terminated)
        /// </summary>
        public string Status { get; set; } = "";

        /// <summary>
        /// When tenancy was created
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
