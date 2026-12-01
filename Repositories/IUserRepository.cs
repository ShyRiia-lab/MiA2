using Crowdfunding_Platform.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Crowdfunding_Platform.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(string id);
    Task<User?> GetByRefreshTokenAsync(string refreshToken);
    Task CreateAsync(User user);
    Task UpdateAsync(User user);
}
