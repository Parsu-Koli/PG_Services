using Data_Access_Layer.Models;

namespace Data_Access_Layer.Repository.Interface
{
    public interface IUserRepository
    {
      
        Task<IEnumerable<User>> GetAllUsersAsync();

        Task<User?> GetUserByIdAsync(int id);

        Task<User?> GetUserByPhoneAsync(string phone);

        Task<bool> UserExistsAsync(int id);

        Task<bool> PhoneExistsAsync(string phone);

        Task<bool> EmailExistsAsync(string email);

        Task<User> AddUserAsync(User user);

        Task<User> UpdateUserAsync(User user);

        Task<bool> DeleteUserAsync(int id);

        Task<IEnumerable<Membership>> GetUserMembershipsAsync(int userId);

        Task<IEnumerable<Notification>> GetUserNotificationsAsync(int userId, int take = 10);

        Task<IEnumerable<Tenancy>> GetUserTenanciesAsync(int userId);
    }
}
