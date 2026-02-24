using BusinessLogic.Interfaces;
using DataAccess.Entities;
using DataAccess.Repositories.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace BusinessLogic.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository) => _repository = repository;

    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }

    public async Task<User?> RegisterAsync(User user, string password)
    {
        var existing = await _repository.GetByEmailAsync(user.Email);
        if (existing != null) return null;

        user.Password = HashPassword(password);
        await _repository.AddAsync(user);
        return user;
    }

    public async Task<User?> LoginAsync(string email, string password)
    {
        var user = await _repository.GetByEmailAsync(email);
        if (user == null) return null;

        var hash = HashPassword(password);
        return user.Password == hash ? user : null;
    }

    public async Task UpdateProfileAsync(User user)
    {
        user.UpdatedAt = DateTimeOffset.UtcNow;
        await _repository.UpdateAsync(user);
    }

    public async Task ChangePasswordAsync(int userId, string newPassword)
    {
        var user = await _repository.GetByIdAsync(userId);
        if (user == null) return;

        user.Password = HashPassword(newPassword);
        user.UpdatedAt = DateTimeOffset.UtcNow;
        await _repository.UpdateAsync(user);
    }
}