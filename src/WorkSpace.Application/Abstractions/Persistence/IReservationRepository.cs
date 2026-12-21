using WorkSpace.Domain.Entities;
using WorkSpace.Application.Common;
using WorkSpace.Application.DTOs.Reservations;

namespace WorkSpace.Application.Abstractions.Persistence;

public interface IReservationRepository
{
    Task<Reservation?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ReservationPersistenceResult> TryCreateAsync(
        Reservation reservation,
        CancellationToken cancellationToken = default);

    Task<PageResult<Reservation>> SearchAsync(
        ReservationSearchCriteria criteria,
        CancellationToken cancellationToken = default);
}
