namespace Business_Logic_Layer.DTO_s
{
    /// <summary>
    /// DTO for updating an existing user (PUT request)
    /// Phone number cannot be changed
    /// </summary>
    public class UserUpdateDto
    {
        /// <summary>
        /// User's full name (optional update)
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Email address (optional update)
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Avatar image URL (optional update)
        /// </summary>
        public string? AvatarUrl { get; set; }

        /// <summary>
        /// Language preference (optional update)
        /// </summary>
        public string? Language { get; set; }
    }
}
