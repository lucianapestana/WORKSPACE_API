using WorkSpace.Domain.Entities;
using WorkSpace.Application.Common;
using WorkSpace.Application.DTOs.Users;

namespace WorkSpace.Application.Abstractions.Persistence;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<User?> GetByIdForUpdateAsync(int id, CancellationToken cancellationToken = default);
    Task<UserResponse?> GetProfileByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);
    Task AddAsync(User user, CancellationToken cancellationToken = default);
    Task<PageResult<UserResponse>> SearchAsync(
        string? searchTerm,
        bool? isActive,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}
