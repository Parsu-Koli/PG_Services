namespace Business_Logic_Layer.DTO_s
{
    /// <summary>
    /// DTO for membership details (user's association with a PG)
    /// </summary>
    public class MembershipResponseDto
    {
        /// <summary>
        /// Membership ID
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
        /// User's role in this PG (Tenant, Manager, Owner)
        /// </summary>
        public string Role { get; set; } = "";

        /// <summary>
        /// Membership status (Invited, Active, Removed)
        /// </summary>
        public string Status { get; set; } = "";

        /// <summary>
        /// When user joined this PG
        /// </summary>
        public DateTime JoinedAt { get; set; }

        /// <summary>
        /// Last membership update
        /// </summary>
        public DateTime UpdatedAt { get; set; }
    }
}
