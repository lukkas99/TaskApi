namespace TaskAppNew.Domain.Interfaces;

using TaskAppNew.Domain.Entities;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(string id);
    Task<User?> GetByEmailAsync(string email);
    Task<User> AddAsync(User user);
    Task<User?> UpdateAsync(string id, User user);
    Task<bool> DeleteAsync(string id);
    Task<bool> EmailExistsAsync(string email);
}
