using Microsoft.AspNetCore.Identity;
using WorkSpace.Application.Abstractions.Security;

namespace WorkSpace.Infrastructure.Security;

internal sealed class PasswordService : IPasswordService
{
    private readonly PasswordHasher<object> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword(new object(), password);

    public bool Verify(string passwordHash, string password) =>
        _hasher.VerifyHashedPassword(new object(), passwordHash, password) != PasswordVerificationResult.Failed;
}
