using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkSpace.Domain.Entities;

namespace WorkSpace.Infrastructure.Persistence.Configurations;

internal sealed class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("Reservations", table =>
        {
            table.HasCheckConstraint("CK_Reservations_ValidPeriod", "[StartsAtUtc] < [EndsAtUtc]");
        });
        builder.HasKey(reservation => reservation.Id);
        builder.Property(reservation => reservation.Id).UseIdentityColumn();
        builder.Property(reservation => reservation.UserId).IsRequired();
        builder.Property(reservation => reservation.RoomId).IsRequired();
        builder.Property(reservation => reservation.StartsAtUtc).IsRequired();
        builder.Property(reservation => reservation.EndsAtUtc).IsRequired();
        builder.Property(reservation => reservation.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(reservation => reservation.CreatedAtUtc).IsRequired();

        builder.HasIndex(reservation => new { reservation.RoomId, reservation.StartsAtUtc })
            .IncludeProperties(reservation => new { reservation.EndsAtUtc, reservation.Status });
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(reservation => reservation.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
