namespace Business_Logic_Layer.DTO_s
{
    /// <summary>
    /// DTO for creating a new user (POST request)
    /// </summary>
    public class UserCreateDto
    {
        /// <summary>
        /// User's full name
        /// </summary>
        public string Name { get; set; } = "";

        /// <summary>
        /// Unique phone number (10 digits) - used for OTP login
        /// </summary>
        public string Phone { get; set; } = "";

        /// <summary>
        /// Optional email address
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Optional avatar image URL
        /// </summary>
        public string? AvatarUrl { get; set; }

        /// <summary>
        /// User language preference (default: "hi")
        /// </summary>
        public string Language { get; set; } = "hi";
    }
}
