using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WorkSpace.Application.Abstractions.Persistence;
using WorkSpace.Application.Abstractions.Security;
using WorkSpace.Application.Features.Auth;
using WorkSpace.Application.Features.Rooms;
using WorkSpace.Application.Features.Reservations;
using WorkSpace.Application.Features.Users;
using WorkSpace.Application.Features.Workspaces;
using WorkSpace.Infrastructure.Persistence;
using WorkSpace.Infrastructure.Repositories;
using WorkSpace.Infrastructure.Security;

namespace WorkSpace.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'DefaultConnection' was not configured.");
        }

        var signingKey = configuration["Jwt:SigningKey"];
        if (string.IsNullOrWhiteSpace(signingKey) || System.Text.Encoding.UTF8.GetByteCount(signingKey) < 32)
        {
            throw new InvalidOperationException("Configure Jwt:SigningKey with at least 32 UTF-8 bytes using user secrets or an environment variable.");
        }
        if (string.IsNullOrWhiteSpace(configuration["Jwt:Issuer"])
            || string.IsNullOrWhiteSpace(configuration["Jwt:Audience"])
            || configuration.GetValue<int>("Jwt:AccessTokenMinutes") <= 0)
        {
            throw new InvalidOperationException("Jwt:Issuer, Jwt:Audience, and a positive Jwt:AccessTokenMinutes value are required.");
        }

        services.AddDbContext<WorkSpaceDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<IWorkspaceRepository, WorkspaceRepository>();
        services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<WorkSpaceDbContext>());
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<IAccessTokenGenerator, JwtAccessTokenGenerator>();
        services.AddScoped<AuthService>();
        services.AddScoped<ReservationService>();
        services.AddScoped<UserService>();
        services.AddScoped<WorkspaceService>();
        services.AddScoped<RoomService>();
        return services;
    }
}
