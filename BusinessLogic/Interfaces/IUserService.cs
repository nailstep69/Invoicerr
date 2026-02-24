using DataAccess.Entities;

namespace BusinessLogic.Interfaces;

public interface IUserService
{
    Task<User?> RegisterAsync(User user, string password);
    Task<User?> LoginAsync(string email, string password);
    Task UpdateProfileAsync(User user);
    Task ChangePasswordAsync(int userId, string newPassword);
}