using WorkSpace.Application.DTOs.Auth;
using WorkSpace.Domain.Entities;

namespace WorkSpace.Application.Abstractions.Security;

public interface IAccessTokenGenerator
{
    AuthResponse Generate(User user);
}
