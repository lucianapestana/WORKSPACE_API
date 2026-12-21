using System.Data;
using Microsoft.EntityFrameworkCore;
using WorkSpace.Application.Abstractions.Persistence;
using WorkSpace.Application.Common;
using WorkSpace.Application.DTOs.Reservations;
using WorkSpace.Domain.Entities;
using WorkSpace.Domain.Enums;
using WorkSpace.Infrastructure.Persistence;

namespace WorkSpace.Infrastructure.Repositories;

internal sealed class ReservationRepository(WorkSpaceDbContext dbContext) : IReservationRepository
{
    public Task<Reservation?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Reservations.SingleOrDefaultAsync(reservation => reservation.Id == id, cancellationToken);

    public async Task<PageResult<Reservation>> SearchAsync(
        ReservationSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Reservations.AsNoTracking().AsQueryable();
        if (criteria.UserId.HasValue)
            query = query.Where(reservation => reservation.UserId == criteria.UserId.Value);
        if (criteria.RoomId.HasValue)
            query = query.Where(reservation => reservation.RoomId == criteria.RoomId.Value);
        if (criteria.Status.HasValue)
            query = query.Where(reservation => reservation.Status == criteria.Status.Value);
        if (criteria.StartsAtOrAfterUtc.HasValue)
            query = query.Where(reservation => reservation.StartsAtUtc >= criteria.StartsAtOrAfterUtc.Value);
        if (criteria.StartsBeforeUtc.HasValue)
            query = query.Where(reservation => reservation.StartsAtUtc < criteria.StartsBeforeUtc.Value);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(reservation => reservation.StartsAtUtc)
            .ThenBy(reservation => reservation.Id)
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .ToListAsync(cancellationToken);
        return new PageResult<Reservation>(items, criteria.Page, criteria.PageSize, totalCount);
    }

    public async Task<ReservationPersistenceResult> TryCreateAsync(
        Reservation reservation,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(
            IsolationLevel.Serializable, cancellationToken);

        var lockedRoom = await dbContext.Rooms
            .FromSqlInterpolated($"SELECT * FROM [Rooms] WITH (UPDLOCK, HOLDLOCK) WHERE [Id] = {reservation.RoomId}")
            .AsNoTracking()
            .SingleOrDefaultAsync(cancellationToken);
        if (lockedRoom is null || !lockedRoom.IsAvailable)
        {
            await transaction.RollbackAsync(cancellationToken);
            return ReservationPersistenceResult.RoomUnavailable;
        }

        var hasOverlap = await dbContext.Reservations.AnyAsync(existing =>
            existing.RoomId == reservation.RoomId
            && existing.Status == ReservationStatus.Confirmed
            && existing.StartsAtUtc < reservation.EndsAtUtc
            && reservation.StartsAtUtc < existing.EndsAtUtc,
            cancellationToken);
        if (hasOverlap)
        {
            await transaction.RollbackAsync(cancellationToken);
            return ReservationPersistenceResult.Conflict;
        }

        await dbContext.Reservations.AddAsync(reservation, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return ReservationPersistenceResult.Created;
    }
}
