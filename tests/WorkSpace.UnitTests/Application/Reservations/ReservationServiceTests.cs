using Xunit;
using WorkSpace.Application.Abstractions.Persistence;
using WorkSpace.Application.Common;
using WorkSpace.Application.DTOs.Reservations;
using WorkSpace.Application.DTOs.Users;
using WorkSpace.Application.Exceptions;
using WorkSpace.Application.Features.Reservations;
using WorkSpace.Domain.Entities;

namespace WorkSpace.UnitTests.Application.Reservations;

public sealed class ReservationServiceTests
{
    [Fact]
    public async Task Create_uses_authenticated_user_and_normalizes_times_to_utc()
    {
        var user = CreateUser("ADA@example.com", 1);
        var room = CreateRoom(10);
        var reservations = new ReservationRepositoryFake(ReservationPersistenceResult.Created);
        var service = CreateService(user, room, reservations);
        var startsAt = new DateTimeOffset(2026, 12, 18, 12, 0, 0, TimeSpan.FromHours(2));
        var endsAt = startsAt.AddHours(1);

        var response = await service.CreateAsync(
            user.Id,
            new CreateReservationRequest(room.Id, startsAt, endsAt));

        Assert.Equal(user.Id, response.UserId);
        Assert.Equal(startsAt.ToUniversalTime(), response.StartsAtUtc);
        Assert.Equal(endsAt.ToUniversalTime(), response.EndsAtUtc);
        Assert.NotNull(reservations.CreatedReservation);
    }

    [Fact]
    public async Task Create_throws_conflict_when_repository_detects_overlap()
    {
        var user = CreateUser("ada@example.com", 1);
        var room = CreateRoom(10);
        var reservations = new ReservationRepositoryFake(ReservationPersistenceResult.Conflict);
        var service = CreateService(user, room, reservations);

        await Assert.ThrowsAsync<ConflictException>(() => service.CreateAsync(
            user.Id,
            new CreateReservationRequest(room.Id, At(10), At(11))));
        Assert.Null(reservations.CreatedReservation);
    }

    [Fact]
    public async Task Cancel_rejects_a_different_user()
    {
        var requestingUser = CreateUser("ada@example.com", 1);
        var reservation = SetId(Reservation.Create(2, 3, At(10), At(11)), 4);
        var reservations = new ReservationRepositoryFake(ReservationPersistenceResult.Created)
        {
            ExistingReservation = reservation
        };
        var service = new ReservationService(
            new UserRepositoryFake(requestingUser), new RoomRepositoryFake(null), reservations, new UnitOfWorkFake());

        await Assert.ThrowsAsync<AccessDeniedException>(() => service.CancelAsync(
            reservation.Id, requestingUser.Id, isAdministrator: false));
    }

    [Fact]
    public async Task Search_limits_non_administrators_to_their_own_reservations()
    {
        var requestedOtherUserId = 99;
        var requestingUser = CreateUser("ada@example.com", 1);
        var reservations = new ReservationRepositoryFake(ReservationPersistenceResult.Created);
        var service = new ReservationService(
            new UserRepositoryFake(requestingUser),
            new RoomRepositoryFake(null),
            reservations,
            new UnitOfWorkFake());
        var criteria = new ReservationSearchCriteria(
            requestedOtherUserId, null, null, null, null, Page: 1, PageSize: 20);

        await service.SearchAsync(requestingUser.Id, isAdministrator: false, criteria: criteria);

        Assert.Equal(requestingUser.Id, reservations.LastSearchCriteria?.UserId);
    }

    private static ReservationService CreateService(User user, Room room, ReservationRepositoryFake reservations) =>
        new(new UserRepositoryFake(user), new RoomRepositoryFake(room), reservations, new UnitOfWorkFake());

    private static User CreateUser(string email, int id) =>
        SetId(User.Create("Ada Lovelace", email, "password-hash"), id);

    private static Room CreateRoom(int id) =>
        SetId(Room.Create(1, "Meeting Room", 8), id);

    private static T SetId<T>(T entity, int id) where T : class
    {
        typeof(T).GetProperty("Id")!.SetValue(entity, id);
        return entity;
    }

    private static DateTimeOffset At(int hour) =>
        new(2026, 12, 18, hour, 0, 0, TimeSpan.Zero);

    private sealed class UserRepositoryFake(User? user) : IUserRepository
    {
        public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult(user?.Id == id ? user : null);

        public Task<User?> GetByIdForUpdateAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult(user?.Id == id ? user : null);

        public Task<UserResponse?> GetProfileByIdAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult(user is not null && user.Id == id
                ? new UserResponse(user.Id, user.Name, user.Email, user.Role, user.IsActive, user.CreatedAtUtc)
                : null);

        public Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default) =>
            Task.FromResult(user?.Email == normalizedEmail ? user : null);

        public Task AddAsync(User newUser, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task<PageResult<UserResponse>> SearchAsync(
            string? searchTerm,
            bool? isActive,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(new PageResult<UserResponse>(Array.Empty<UserResponse>(), page, pageSize, 0));
    }

    private sealed class RoomRepositoryFake(Room? room) : IRoomRepository
    {
        public Task<Room?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult(room?.Id == id ? room : null);

        public Task<PageResult<Room>> SearchAsync(
            int workspaceId,
            int? minimumCapacity,
            int? maximumCapacity,
            bool? isAvailable,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(new PageResult<Room>(Array.Empty<Room>(), page, pageSize, 0));

        public Task AddAsync(Room newRoom, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private sealed class ReservationRepositoryFake(ReservationPersistenceResult createResult) : IReservationRepository
    {
        public Reservation? CreatedReservation { get; private set; }
        public Reservation? ExistingReservation { get; init; }
        public ReservationSearchCriteria? LastSearchCriteria { get; private set; }

        public Task<Reservation?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult(ExistingReservation?.Id == id ? ExistingReservation : null);

        public Task<ReservationPersistenceResult> TryCreateAsync(
            Reservation reservation,
            CancellationToken cancellationToken = default)
        {
            if (createResult == ReservationPersistenceResult.Created)
                CreatedReservation = reservation;
            return Task.FromResult(createResult);
        }

        public Task<PageResult<Reservation>> SearchAsync(
            ReservationSearchCriteria criteria,
            CancellationToken cancellationToken = default)
        {
            LastSearchCriteria = criteria;
            return Task.FromResult(new PageResult<Reservation>(Array.Empty<Reservation>(), criteria.Page, criteria.PageSize, 0));
        }
    }

    private sealed class UnitOfWorkFake : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(1);
    }

}
