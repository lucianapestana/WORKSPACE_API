using WorkSpace.Domain.Enums;
using WorkSpace.Domain.Exceptions;

namespace WorkSpace.Domain.Entities;

public sealed class User
{
    private User() { }

    private User(string name, string email, string passwordHash, UserRole role)
    {
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
        IsActive = true;
        CreatedAtUtc = DateTimeOffset.UtcNow;
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }

    public static User Create(string name, string email, string passwordHash, UserRole role = UserRole.Customer)
    {
        name = RequireText(name, nameof(name));
        email = RequireText(email, nameof(email)).ToLowerInvariant();
        passwordHash = RequireText(passwordHash, nameof(passwordHash));

        if (!email.Contains('@', StringComparison.Ordinal) || email.StartsWith('@') || email.EndsWith('@'))
            throw new DomainException("The email address is invalid.");
        if (!Enum.IsDefined(role))
            throw new DomainException("The user role is invalid.");

        return new User(name, email, passwordHash, role);
    }

    public void ChangeName(string name) => Name = RequireText(name, nameof(name));
    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;

    private static string RequireText(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException($"{parameterName} is required.");
        return value.Trim();
    }
}
