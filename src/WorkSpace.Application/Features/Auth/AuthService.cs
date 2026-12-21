using WorkSpace.Application.Abstractions.Persistence;
using WorkSpace.Application.Abstractions.Security;
using WorkSpace.Application.DTOs.Auth;
using WorkSpace.Application.Exceptions;
using WorkSpace.Domain.Entities;
using WorkSpace.Domain.Exceptions;

namespace WorkSpace.Application.Features.Auth;

public sealed class AuthService(
    IUserRepository userRepository,
    IPasswordService passwordService,
    IAccessTokenGenerator accessTokenGenerator,
    IUnitOfWork unitOfWork)
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidatePassword(request.Password);

        var normalizedEmail = request.Email?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalizedEmail))
            throw new DomainException("Email is required.");
        if (await userRepository.GetByEmailAsync(normalizedEmail, cancellationToken) is not null)
            throw new ConflictException("An account with this email already exists.");

        var user = User.Create(request.Name, normalizedEmail, passwordService.Hash(request.Password));
        await userRepository.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return accessTokenGenerator.Generate(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var normalizedEmail = request.Email?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalizedEmail) || string.IsNullOrEmpty(request.Password))
            throw new AuthenticationFailedException();

        var user = await userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
        if (user is null || !user.IsActive || !passwordService.Verify(user.PasswordHash, request.Password))
            throw new AuthenticationFailedException();

        return accessTokenGenerator.Generate(user);
    }

    private static void ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 12 || password.Length > 128)
            throw new DomainException("Password must contain between 12 and 128 characters.");
    }
}
