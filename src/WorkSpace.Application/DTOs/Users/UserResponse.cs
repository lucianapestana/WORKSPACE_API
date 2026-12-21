using WorkSpace.Domain.Enums;

namespace WorkSpace.Application.DTOs.Users;

public sealed record UserResponse(
    int Id,
    string Name,
    string Email,
    UserRole Role,
    bool IsActive,
    DateTimeOffset CreatedAtUtc);
