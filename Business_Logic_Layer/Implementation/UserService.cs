using Business_Logic_Layer.DTO_s;
using Business_Logic_Layer.Interface;
using Data_Access_Layer.Models;
using Data_Access_Layer.Repository.Interface;

namespace Business_Logic_Layer.Implementation
{
    public class UserService : IUserServices
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        /// <summary>
        /// Get all users
        /// </summary>
        public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllUsersAsync();

            return users.Select(u => MapToUserResponseDto(u)).ToList();
        }

        /// <summary>
        /// Get user by ID with basic details
        /// </summary>
        public async Task<UserResponseDto?> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);

            if (user == null)
                return null;

            return MapToUserResponseDto(user);
        }

        /// <summary>
        /// Get complete user profile with related data
        /// </summary>
        public async Task<UserDetailResponseDto?> GetUserDetailByIdAsync(int id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);

            if (user == null)
                return null;

            var memberships = await _userRepository.GetUserMembershipsAsync(id);
            var notifications = await _userRepository.GetUserNotificationsAsync(id, 10);
            var tenancies = await _userRepository.GetUserTenanciesAsync(id);

            return new UserDetailResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Phone = user.Phone,
                Email = user.Email,
                AvatarUrl = user.AvatarUrl,
                Language = user.Language,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                Memberships = memberships.Select(m => MapToMembershipDto(m)).ToList(),
                Tenancies = tenancies.Select(t => MapToUserTenancyDto(t)).ToList(),
                RecentNotifications = notifications.Select(n => MapToNotificationDto(n)).ToList()
            };
        }

        /// <summary>
        /// Get user by phone number
        /// </summary>
        public async Task<UserResponseDto?> GetUserByPhoneAsync(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return null;

            var user = await _userRepository.GetUserByPhoneAsync(phone);

            if (user == null)
                return null;

            return MapToUserResponseDto(user);
        }

        /// <summary>
        /// Create a new user
        /// </summary>
        public async Task<UserResponseDto> CreateUserAsync(UserCreateDto createDto)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(createDto.Name))
                throw new ArgumentException("Name is required.");

            if (string.IsNullOrWhiteSpace(createDto.Phone))
                throw new ArgumentException("Phone number is required.");

            // Validate phone format (10 digits)
            if (!IsValidPhone(createDto.Phone)) 
                throw new ArgumentException("Phone number must be exactly 10 digits.");

            // Check if phone already exists
            if (await _userRepository.PhoneExistsAsync(createDto.Phone))
                throw new InvalidOperationException("Phone number already registered.");

            // Check if email exists (if provided)
            if (!string.IsNullOrWhiteSpace(createDto.Email) && await _userRepository.EmailExistsAsync(createDto.Email))
                throw new InvalidOperationException("Email already registered.");

            var user = new User
            {
                Name = createDto.Name.Trim(),
                Phone = createDto.Phone.Trim(),
                Email = string.IsNullOrWhiteSpace(createDto.Email) ? null : createDto.Email.Trim(),
                AvatarUrl = createDto.AvatarUrl,
                Language = string.IsNullOrWhiteSpace(createDto.Language) ? "hi" : createDto.Language
            };

            var createdUser = await _userRepository.AddUserAsync(user);

            return MapToUserResponseDto(createdUser);
        }

        /// <summary>
        /// Update existing user
        /// </summary>
        public async Task<UserResponseDto> UpdateUserAsync(int id, UserUpdateDto updateDto)
        {
            var user = await _userRepository.GetUserByIdAsync(id);

            if (user == null)
                throw new KeyNotFoundException($"User with ID {id} not found.");

            // Update allowed fields
            if (!string.IsNullOrWhiteSpace(updateDto.Name))
                user.Name = updateDto.Name.Trim();

            if (updateDto.Email != null)
            {
                if (!string.IsNullOrWhiteSpace(updateDto.Email))
                {
                    // Check if new email is already in use by another user
                    var existingEmail = await _userRepository.EmailExistsAsync(updateDto.Email);
                    if (existingEmail && user.Email != updateDto.Email)
                        throw new InvalidOperationException("Email already in use by another user.");

                    user.Email = updateDto.Email.Trim();
                }
                else
                {
                    user.Email = null;
                }
            }

            if (!string.IsNullOrWhiteSpace(updateDto.AvatarUrl))
                user.AvatarUrl = updateDto.AvatarUrl;

            if (!string.IsNullOrWhiteSpace(updateDto.Language))
                user.Language = updateDto.Language;

            var updatedUser = await _userRepository.UpdateUserAsync(user);

            return MapToUserResponseDto(updatedUser);
        }

        /// <summary>
        /// Delete user by ID
        /// </summary>
        public async Task<bool> DeleteUserAsync(int id)
        {
            var exists = await _userRepository.UserExistsAsync(id);

            if (!exists)
                return false;

            return await _userRepository.DeleteUserAsync(id);
        }

        /// <summary>
        /// Get user's memberships
        /// </summary>
        public async Task<IEnumerable<MembershipResponseDto>> GetUserMembershipsAsync(int userId)
        {
            var memberships = await _userRepository.GetUserMembershipsAsync(userId);

            return memberships.Select(m => MapToMembershipDto(m)).ToList();
        }

        /// <summary>
        /// Get user's notifications
        /// </summary>
        public async Task<IEnumerable<NotificationResponseDto>> GetUserNotificationsAsync(int userId)
        {
            var notifications = await _userRepository.GetUserNotificationsAsync(userId);

            return notifications.Select(n => MapToNotificationDto(n)).ToList();
        }

        /// <summary>
        /// Get user's tenancies
        /// </summary>
        public async Task<IEnumerable<UserTenancyResponseDto>> GetUserTenanciesAsync(int userId)
        {
            var tenancies = await _userRepository.GetUserTenanciesAsync(userId);

            return tenancies.Select(t => MapToUserTenancyDto(t)).ToList();
        }

        /// <summary>
        /// Check if user exists
        /// </summary>
        public async Task<bool> UserExistsAsync(int id)
        {
            return await _userRepository.UserExistsAsync(id);
        }

        /// <summary>
        /// Check if phone is already registered
        /// </summary>
        public async Task<bool> PhoneExistsAsync(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            return await _userRepository.PhoneExistsAsync(phone.Trim());
        }

        // ========== PRIVATE HELPER METHODS ==========

        private static UserResponseDto MapToUserResponseDto(User user)
        {
            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Phone = user.Phone,
                Email = user.Email,
                AvatarUrl = user.AvatarUrl,
                Language = user.Language,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                MembershipsCount = user.Memberships?.Count ?? 0,
                TenanciesCount = user.Tenancies?.Count(t => t.Status == "active") ?? 0,
                UnreadNotificationsCount = user.Notifications?.Count(n => n.Status == "pending") ?? 0
            };
        }

        private static MembershipResponseDto MapToMembershipDto(Membership membership)
        {
            return new MembershipResponseDto
            {
                Id = membership.Id,
                PgId = membership.PgId,
                PgName = membership.Pg?.Name ?? "",
                Role = membership.Role.ToString(),
                Status = membership.Status.ToString(),
                JoinedAt = membership.CreatedAt,
                UpdatedAt = membership.UpdatedAt
            };
        }

        private static UserTenancyResponseDto MapToUserTenancyDto(Tenancy tenancy)
        {
            return new UserTenancyResponseDto
            {
                Id = tenancy.Id,
                PgId = tenancy.PgId,
                PgName = tenancy.Bed?.Room != null ? "" : "",
                RoomNo = tenancy.Bed?.Room?.RoomNo ?? 0,
                BedLabel = tenancy.Bed?.BedLabel ?? "",
                Rent = tenancy.Rent,
                MoveInDate = tenancy.MoveInDate,
                MoveOutDate = tenancy.MoveOutDate,
                Status = tenancy.Status,
                CreatedAt = tenancy.CreatedAt
            };
        }

        private static NotificationResponseDto MapToNotificationDto(Notification notification)
        {
            return new NotificationResponseDto
            {
                Id = notification.Id,
                Channel = notification.Channel,
                Type = notification.Type,
                Payload = notification.Payload,
                Status = notification.Status,
                SentAt = notification.SentAt,
                CreatedAt = notification.CreatedAt,
                IsRead = notification.Status != "pending"
            };
        }

        /// <summary>
        /// Validate phone number format (10 digits)
        /// </summary>
        private static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            return phone.Length == 10 && phone.All(char.IsDigit);
        }
    }
}
