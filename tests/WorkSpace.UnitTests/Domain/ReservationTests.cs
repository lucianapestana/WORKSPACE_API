using Xunit;
using WorkSpace.Domain.Entities;
using WorkSpace.Domain.Enums;
using WorkSpace.Domain.Exceptions;

namespace WorkSpace.UnitTests.Domain;

public sealed class ReservationTests
{
    [Fact]
    public void Create_throws_when_end_is_not_after_start()
    {
        var startsAt = new DateTimeOffset(2026, 12, 18, 10, 0, 0, TimeSpan.Zero);

        Assert.Throws<DomainException>(() => Reservation.Create(1, 1, startsAt, startsAt));
    }

    [Fact]
    public void Overlaps_returns_true_for_intersecting_confirmed_periods()
    {
        var reservation = CreateReservation(10, 12);

        Assert.True(reservation.Overlaps(At(11), At(13)));
    }

    [Fact]
    public void Overlaps_returns_false_for_adjacent_periods()
    {
        var reservation = CreateReservation(10, 11);

        Assert.False(reservation.Overlaps(At(11), At(12)));
    }

    [Fact]
    public void Cancelled_reservation_does_not_overlap()
    {
        var reservation = CreateReservation(10, 12);
        reservation.Cancel();

        Assert.Equal(ReservationStatus.Cancelled, reservation.Status);
        Assert.False(reservation.Overlaps(At(11), At(13)));
    }

    private static Reservation CreateReservation(int startHour, int endHour) =>
        Reservation.Create(1, 1, At(startHour), At(endHour));

    private static DateTimeOffset At(int hour) =>
        new(2026, 12, 18, hour, 0, 0, TimeSpan.Zero);
}
