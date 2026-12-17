namespace Business_Logic_Layer.DTO_s
{
    /// <summary>
    /// DTO for user response (GET requests)
    /// Contains user details with counts
    /// </summary>
    public class UserResponseDto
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
        /// Count of PG memberships
        /// </summary>
        public int MembershipsCount { get; set; } = 0;

        /// <summary>
        /// Count of active tenancies
        /// </summary>
        public int TenanciesCount { get; set; } = 0;

        /// <summary>
        /// Count of unread notifications
        /// </summary>
        public int UnreadNotificationsCount { get; set; } = 0;
    }
}
