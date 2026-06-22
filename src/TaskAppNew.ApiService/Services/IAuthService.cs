namespace TaskAppNew.ApiService.Services;

using TaskAppNew.ApiService.Models;
using TaskAppNew.Domain.Entities;

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<User?> GetUserByIdAsync(string userId);
    string GenerateJwtToken(User user);
}
