using Business_Logic_Layer.DTO_s;

namespace Business_Logic_Layer.Interface
{
    public interface IUserServices
    {
        /// <summary>
        /// Get all users
        /// </summary>
        Task<IEnumerable<UserResponseDto>> GetAllUsersAsync();

        /// <summary>
        /// Get user by ID with basic details
        /// </summary>
        Task<UserResponseDto?> GetUserByIdAsync(int id);

        /// <summary>
        /// Get complete user profile with related data
        /// </summary>
        Task<UserDetailResponseDto?> GetUserDetailByIdAsync(int id);

        /// <summary>
        /// Get user by phone number
        /// </summary>
        Task<UserResponseDto?> GetUserByPhoneAsync(string phone);

        /// <summary>
        /// Create a new user
        /// </summary>
        Task<UserResponseDto> CreateUserAsync(UserCreateDto createDto);

        /// <summary>
        /// Update existing user
        /// </summary>
        Task<UserResponseDto> UpdateUserAsync(int id, UserUpdateDto updateDto);

        /// <summary>
        /// Delete user by ID
        /// </summary>
        Task<bool> DeleteUserAsync(int id);

        /// <summary>
        /// Get user's PG memberships
        /// </summary>
        Task<IEnumerable<MembershipResponseDto>> GetUserMembershipsAsync(int userId);

        /// <summary>
        /// Get user's notifications
        /// </summary>
        Task<IEnumerable<NotificationResponseDto>> GetUserNotificationsAsync(int userId);

        /// <summary>
        /// Get user's active tenancies
        /// </summary>
        Task<IEnumerable<UserTenancyResponseDto>> GetUserTenanciesAsync(int userId);

        /// <summary>
        /// Check if user exists
        /// </summary>
        Task<bool> UserExistsAsync(int id);

        /// <summary>
        /// Check if phone number is already registered
        /// </summary>
        Task<bool> PhoneExistsAsync(string phone);
    }
}
