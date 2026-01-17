using SaaSStarterKit.Core.Entities;

namespace SaaSStarterKit.Core.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByRefreshTokenAsync(string refreshToken);
    Task<IEnumerable<User>> GetUsersWithSubscriptionsAsync();
    Task<(IEnumerable<User> Users, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search = null);
}
