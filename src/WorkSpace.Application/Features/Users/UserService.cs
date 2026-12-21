using WorkSpace.Application.Abstractions.Persistence;
using WorkSpace.Application.Common;
using WorkSpace.Application.DTOs.Users;
using WorkSpace.Application.Exceptions;
using WorkSpace.Domain.Entities;
using WorkSpace.Domain.Enums;
using WorkSpace.Domain.Exceptions;

namespace WorkSpace.Application.Features.Users;

public sealed class UserService(IUserRepository userRepository, IUnitOfWork unitOfWork)
{
    public async Task<UserResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetProfileByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("User", id);
        if (!user.IsActive)
            throw new AccessDeniedException();
        return user;
    }

    public async Task<UserResponse> UpdateNameAsync(
        int id,
        UpdateUserProfileRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var user = await userRepository.GetByIdForUpdateAsync(id, cancellationToken)
            ?? throw new NotFoundException("User", id);
        EnsureActive(user);
        user.ChangeName(request.Name);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToResponse(user);
    }

    public async Task<PageResult<UserResponse>> SearchAsync(
        int requestingAdministratorId,
        UserSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        await EnsureAdministratorAsync(requestingAdministratorId, cancellationToken);
        ValidatePage(criteria.Page, criteria.PageSize);
        if (criteria.SearchTerm?.Length > 256)
            throw new DomainException("Search term must not exceed 256 characters.");
        var result = await userRepository.SearchAsync(
            criteria.SearchTerm?.Trim(), criteria.IsActive, criteria.Page, criteria.PageSize, cancellationToken);
        return new PageResult<UserResponse>(result.Items, criteria.Page, criteria.PageSize, result.TotalCount);
    }

    public async Task SetActiveAsync(
        int requestingAdministratorId,
        int id,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        await EnsureAdministratorAsync(requestingAdministratorId, cancellationToken);
        var user = await userRepository.GetByIdForUpdateAsync(id, cancellationToken)
            ?? throw new NotFoundException("User", id);
        if (isActive)
            user.Activate();
        else
            user.Deactivate();
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureAdministratorAsync(int userId, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null || !user.IsActive || user.Role != UserRole.Administrator)
            throw new AccessDeniedException();
    }

    private static void EnsureActive(User user)
    {
        if (!user.IsActive)
            throw new AccessDeniedException();
    }

    private static void ValidatePage(int page, int pageSize)
    {
        if (page < 1 || pageSize is < 1 or > 100 || (long)(page - 1) * pageSize > int.MaxValue)
            throw new DomainException("Page must be positive and pageSize must be between 1 and 100.");
    }

    private static UserResponse ToResponse(User user) => new(
        user.Id, user.Name, user.Email, user.Role, user.IsActive, user.CreatedAtUtc);
}
