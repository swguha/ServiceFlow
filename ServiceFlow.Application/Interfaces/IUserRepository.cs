using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByRefreshTokenAsync(string token); // Fixes Error #5
    Task AddAsync(User user);
    Task UpdateAsync(User user); // Fixes Error #1, #6, #7
    Task<bool> SaveChangesAsync();
}