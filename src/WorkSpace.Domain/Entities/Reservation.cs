using WorkSpace.Domain.Enums;
using WorkSpace.Domain.Exceptions;

namespace WorkSpace.Domain.Entities;

public sealed class Reservation
{
    private Reservation() { }

    private Reservation(int userId, int roomId, DateTimeOffset startsAtUtc, DateTimeOffset endsAtUtc)
    {
        UserId = userId;
        RoomId = roomId;
        StartsAtUtc = startsAtUtc;
        EndsAtUtc = endsAtUtc;
        Status = ReservationStatus.Confirmed;
        CreatedAtUtc = DateTimeOffset.UtcNow;
    }

    public int Id { get; private set; }
    public int UserId { get; private set; }
    public int RoomId { get; private set; }
    public DateTimeOffset StartsAtUtc { get; private set; }
    public DateTimeOffset EndsAtUtc { get; private set; }
    public ReservationStatus Status { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }

    public static Reservation Create(int userId, int roomId, DateTimeOffset startsAtUtc, DateTimeOffset endsAtUtc)
    {
        if (userId <= 0)
            throw new DomainException("A user is required for the reservation.");
        if (roomId <= 0)
            throw new DomainException("A room is required for the reservation.");
        if (startsAtUtc >= endsAtUtc)
            throw new DomainException("The reservation end time must be after its start time.");
        return new Reservation(userId, roomId, startsAtUtc, endsAtUtc);
    }

    public bool Overlaps(DateTimeOffset startsAtUtc, DateTimeOffset endsAtUtc)
    {
        if (startsAtUtc >= endsAtUtc)
            throw new DomainException("The requested end time must be after its start time.");
        return Status == ReservationStatus.Confirmed
            && StartsAtUtc < endsAtUtc
            && startsAtUtc < EndsAtUtc;
    }

    public void Cancel()
    {
        if (Status == ReservationStatus.Cancelled)
            throw new DomainException("The reservation is already cancelled.");
        Status = ReservationStatus.Cancelled;
    }
}
