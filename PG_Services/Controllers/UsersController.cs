using Business_Logic_Layer.DTO_s;
using Business_Logic_Layer.Interface;
using Microsoft.AspNetCore.Mvc;

namespace PG_Services.Controllers
{
   
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UsersController : ControllerBase
    {
        private readonly IUserServices _userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserServices userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        /// <summary>
        /// Get all users
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetAllUsers()
        {
            try
            {
                _logger.LogInformation("Getting all users");
                var users = await _userService.GetAllUsersAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all users");
                return StatusCode(500, new { message = "An error occurred while retrieving users" });
            }
        }

        /// <summary>
        /// Get user by ID with basic details
        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponseDto>> GetUserById(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { message = "User ID must be greater than 0" });

                _logger.LogInformation($"Getting user with ID: {id}");
                var user = await _userService.GetUserByIdAsync(id);

                if (user == null)
                    return NotFound(new { message = $"User with ID {id} not found" });

                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting user with ID: {id}");
                return StatusCode(500, new { message = "An error occurred while retrieving the user" });
            }
        }

        /// <summary>
        /// Get complete user profile with related data (memberships, tenancies, notifications)
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>Complete user profile</returns>
        /// <response code="200">Returns detailed user profile</response>
        /// <response code="404">User not found</response>
        /// <response code="500">Internal server error</response>
        [HttpGet("{id}/detail")]
        public async Task<ActionResult<UserDetailResponseDto>> GetUserDetail(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { message = "User ID must be greater than 0" });

                _logger.LogInformation($"Getting detailed user profile for ID: {id}");
                var user = await _userService.GetUserDetailByIdAsync(id);

                if (user == null)
                    return NotFound(new { message = $"User with ID {id} not found" });

                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting detailed user profile for ID: {id}");
                return StatusCode(500, new { message = "An error occurred while retrieving the user" });
            }
        }

        /// <summary>
        /// Get user by phone number
        /// </summary>
        [HttpGet("phone/{phone}")]
        public async Task<ActionResult<UserResponseDto>> GetUserByPhone(string phone)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(phone))
                    return BadRequest(new { message = "Phone number is required" });

                _logger.LogInformation($"Getting user with phone: {phone}");
                var user = await _userService.GetUserByPhoneAsync(phone);

                if (user == null)
                    return NotFound(new { message = $"User with phone {phone} not found" });

                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting user with phone: {phone}");
                return StatusCode(500, new { message = "An error occurred while retrieving the user" });
            }
        }

        /// <summary>
        /// Create a new user
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<UserResponseDto>> CreateUser([FromBody] UserCreateDto createDto)
        {
            try
            {
                if (createDto == null)
                    return BadRequest(new { message = "User data is required" });

                _logger.LogInformation($"Creating new user with phone: {createDto.Phone}");
                var user = await _userService.CreateUserAsync(createDto);

                return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error during user creation");
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Conflict during user creation");
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user");
                return StatusCode(500, new { message = "An error occurred while creating the user" });
            }
        }

        /// <summary>
        /// Update existing user
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<UserResponseDto>> UpdateUser(int id, [FromBody] UserUpdateDto updateDto)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { message = "User ID must be greater than 0" });

                if (updateDto == null)
                    return BadRequest(new { message = "Update data is required" });

                _logger.LogInformation($"Updating user with ID: {id}");
                var user = await _userService.UpdateUserAsync(id, updateDto);

                return Ok(user);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, $"User not found during update: {id}");
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, $"Conflict error during update: {id}");
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating user with ID: {id}");
                return StatusCode(500, new { message = "An error occurred while updating the user" });
            }
        }

        /// <summary>
        /// Delete user by ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { message = "User ID must be greater than 0" });

                _logger.LogInformation($"Deleting user with ID: {id}");
                var result = await _userService.DeleteUserAsync(id);

                if (!result)
                    return NotFound(new { message = $"User with ID {id} not found" });

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting user with ID: {id}");
                return StatusCode(500, new { message = "An error occurred while deleting the user" });
            }
        }

        /// <summary>
        /// Get user's PG memberships
        [HttpGet("{userId}/memberships")]
        public async Task<ActionResult<IEnumerable<MembershipResponseDto>>> GetUserMemberships(int userId)
        {
            try
            {
                if (userId <= 0)
                    return BadRequest(new { message = "User ID must be greater than 0" });

                // Check if user exists
                if (!await _userService.UserExistsAsync(userId))
                    return NotFound(new { message = $"User with ID {userId} not found" });

                _logger.LogInformation($"Getting memberships for user ID: {userId}");
                var memberships = await _userService.GetUserMembershipsAsync(userId);

                return Ok(memberships);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting memberships for user ID: {userId}");
                return StatusCode(500, new { message = "An error occurred while retrieving memberships" });
            }
        }

        /// <summary>
        /// Get user's notifications
        [HttpGet("{userId}/notifications")]
        public async Task<ActionResult<IEnumerable<NotificationResponseDto>>> GetUserNotifications(int userId)
        {
            try
            {
                if (userId <= 0)
                    return BadRequest(new { message = "User ID must be greater than 0" });

                // Check if user exists
                if (!await _userService.UserExistsAsync(userId))
                    return NotFound(new { message = $"User with ID {userId} not found" });

                _logger.LogInformation($"Getting notifications for user ID: {userId}");
                var notifications = await _userService.GetUserNotificationsAsync(userId);

                return Ok(notifications);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting notifications for user ID: {userId}");
                return StatusCode(500, new { message = "An error occurred while retrieving notifications" });
            }
        }

        /// <summary>
        /// Get user's tenancies
        [HttpGet("{userId}/tenancies")]
        public async Task<ActionResult<IEnumerable<UserTenancyResponseDto>>> GetUserTenancies(int userId)
        {
            try
            {
                if (userId <= 0)
                    return BadRequest(new { message = "User ID must be greater than 0" });

                // Check if user exists
                if (!await _userService.UserExistsAsync(userId))
                    return NotFound(new { message = $"User with ID {userId} not found" });

                _logger.LogInformation($"Getting tenancies for user ID: {userId}");
                var tenancies = await _userService.GetUserTenanciesAsync(userId);

                return Ok(tenancies);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting tenancies for user ID: {userId}");
                return StatusCode(500, new { message = "An error occurred while retrieving tenancies" });
            }
        }

        /// <summary>
        /// Check if phone number is already registered
        [HttpGet("check-available-phone/{phone}")]
        public async Task<ActionResult<object>> CheckPhoneAvailability(string phone)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(phone))
                    return BadRequest(new { message = "Phone number is required" });

                _logger.LogInformation($"Checking phone availability: {phone}");
                var exists = await _userService.PhoneExistsAsync(phone);

                return Ok(new { phone = phone, isAvailable = !exists });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error checking phone availability: {phone}");
                return StatusCode(500, new { message = "An error occurred while checking phone availability" });
            }
        }
    }
}
