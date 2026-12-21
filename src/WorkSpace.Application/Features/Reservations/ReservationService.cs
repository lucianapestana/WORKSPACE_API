using WorkSpace.Application.Abstractions.Persistence;
using WorkSpace.Application.Common;
using WorkSpace.Application.DTOs.Reservations;
using WorkSpace.Application.Exceptions;
using WorkSpace.Domain.Entities;
using WorkSpace.Domain.Enums;
using WorkSpace.Domain.Exceptions;

namespace WorkSpace.Application.Features.Reservations;

public sealed class ReservationService(
    IUserRepository userRepository,
    IRoomRepository roomRepository,
    IReservationRepository reservationRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<ReservationResponse> CreateAsync(
        int requestingUserId,
        CreateReservationRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var user = await userRepository.GetByIdAsync(requestingUserId, cancellationToken)
            ?? throw new NotFoundException("User", requestingUserId);
        if (!user.IsActive)
            throw new AccessDeniedException();

        var room = await roomRepository.GetByIdAsync(request.RoomId, cancellationToken)
            ?? throw new NotFoundException("Room", request.RoomId);
        if (!room.IsAvailable)
            throw new ConflictException("The room is not available for reservations.");

        var startsAtUtc = request.StartsAt.ToUniversalTime();
        var endsAtUtc = request.EndsAt.ToUniversalTime();

        var reservation = Reservation.Create(user.Id, room.Id, startsAtUtc, endsAtUtc);
        var persistenceResult = await reservationRepository.TryCreateAsync(reservation, cancellationToken);
        if (persistenceResult == ReservationPersistenceResult.Conflict)
            throw new ConflictException("The room already has a reservation during the requested period.");
        if (persistenceResult == ReservationPersistenceResult.RoomUnavailable)
            throw new ConflictException("The room is not available for reservations.");

        return ToResponse(reservation);
    }

    public async Task CancelAsync(
        int reservationId,
        int requestingUserId,
        bool isAdministrator,
        CancellationToken cancellationToken = default)
    {
        var requestingUser = await userRepository.GetByIdAsync(requestingUserId, cancellationToken);
        if (requestingUser is null || !requestingUser.IsActive
            || (isAdministrator && requestingUser.Role != UserRole.Administrator))
            throw new AccessDeniedException();

        var reservation = await reservationRepository.GetByIdAsync(reservationId, cancellationToken)
            ?? throw new NotFoundException("Reservation", reservationId);

        if (!isAdministrator && reservation.UserId != requestingUserId)
            throw new AccessDeniedException();

        reservation.Cancel();
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<PageResult<ReservationResponse>> SearchAsync(
        int requestingUserId,
        bool isAdministrator,
        ReservationSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        var requestingUser = await userRepository.GetByIdAsync(requestingUserId, cancellationToken);
        if (requestingUser is null || !requestingUser.IsActive
            || (isAdministrator && requestingUser.Role != UserRole.Administrator))
            throw new AccessDeniedException();
        if (criteria.Page < 1 || criteria.PageSize is < 1 or > 100
            || (long)(criteria.Page - 1) * criteria.PageSize > int.MaxValue)
            throw new DomainException("Page must be positive and pageSize must be between 1 and 100.");
        if (criteria.StartsAtOrAfterUtc.HasValue && criteria.StartsBeforeUtc.HasValue
            && criteria.StartsAtOrAfterUtc.Value > criteria.StartsBeforeUtc.Value)
            throw new DomainException("The start of the filter period must be before its end.");
        if (criteria.RoomId <= 0 || criteria.UserId <= 0)
            throw new DomainException("Filter identifiers must not be empty.");
        if (criteria.Status.HasValue && !Enum.IsDefined(criteria.Status.Value))
            throw new DomainException("The reservation status filter is invalid.");

        var scopedCriteria = criteria with
        {
            UserId = isAdministrator ? criteria.UserId : requestingUserId,
            StartsAtOrAfterUtc = criteria.StartsAtOrAfterUtc?.ToUniversalTime(),
            StartsBeforeUtc = criteria.StartsBeforeUtc?.ToUniversalTime()
        };
        var result = await reservationRepository.SearchAsync(scopedCriteria, cancellationToken);
        return new PageResult<ReservationResponse>(result.Items.Select(ToResponse).ToArray(),
            result.Page, result.PageSize, result.TotalCount);
    }

    private static ReservationResponse ToResponse(Reservation reservation) => new(
        reservation.Id,
        reservation.UserId,
        reservation.RoomId,
        reservation.StartsAtUtc,
        reservation.EndsAtUtc,
        reservation.Status,
        reservation.CreatedAtUtc);
}
