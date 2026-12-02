using Crowdfunding_Platform2.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Crowdfunding_Platform2.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(string id);
    Task<User?> GetByRefreshTokenAsync(string refreshToken);
    Task CreateAsync(User user);
    Task UpdateAsync(User user);
}
