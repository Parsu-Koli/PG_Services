namespace Business_Logic_Layer.DTO_s
{
    /// <summary>
    /// DTO for detailed user profile including related data
    /// </summary>
    public class UserDetailResponseDto
    {
        /// <summary>
        /// User ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// User's full name
        /// </summary>
        public string Name { get; set; } = "";

        /// <summary>
        /// User's phone number
        /// </summary>
        public string Phone { get; set; } = "";

        /// <summary>
        /// User's email address
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// User's avatar image URL
        /// </summary>
        public string? AvatarUrl { get; set; }

        /// <summary>
        /// Language preference
        /// </summary>
        public string Language { get; set; } = "hi";

        /// <summary>
        /// User account created date
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// User account last updated date
        /// </summary>
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// User's PG memberships with details
        /// </summary>
        public List<MembershipResponseDto> Memberships { get; set; } = new();

        /// <summary>
        /// User's active tenancies with details
        /// </summary>
        public List<UserTenancyResponseDto> Tenancies { get; set; } = new();

        /// <summary>
        /// Recent notifications (last 10)
        /// </summary>
        public List<NotificationResponseDto> RecentNotifications { get; set; } = new();
    }
}
