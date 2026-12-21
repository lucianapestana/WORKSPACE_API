namespace WorkSpace.Application.DTOs.Users;

public sealed record UserSearchCriteria(string? SearchTerm, bool? IsActive, int Page, int PageSize);
