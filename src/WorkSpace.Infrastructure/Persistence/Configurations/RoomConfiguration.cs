using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkSpace.Domain.Entities;

namespace WorkSpace.Infrastructure.Persistence.Configurations;

internal sealed class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.ToTable("Rooms");
        builder.HasKey(room => room.Id);
        builder.Property(room => room.Id).UseIdentityColumn();
        builder.Property(room => room.WorkspaceId).IsRequired();
        builder.Property(room => room.Name).HasMaxLength(120).IsRequired();
        builder.Property(room => room.Capacity).IsRequired();
        builder.ToTable(table => table.HasCheckConstraint("CK_Rooms_Capacity_Positive", "[Capacity] > 0"));
        builder.Property(room => room.IsAvailable).IsRequired();
        builder.Property(room => room.CreatedAtUtc).IsRequired();
        builder.Ignore(room => room.Amenities);

        var amenities = builder.Property<List<string>>("_amenities")
            .HasColumnName("AmenitiesJson")
            .HasColumnType("nvarchar(max)")
            .HasConversion(
                value => JsonSerializer.Serialize(value, (JsonSerializerOptions?)null),
                value => JsonSerializer.Deserialize<List<string>>(value, (JsonSerializerOptions?)null) ?? new List<string>());
        amenities.Metadata.SetValueComparer(new ValueComparer<List<string>>(
            (left, right) => left!.SequenceEqual(right!),
            value => value.Aggregate(0, (hash, item) => HashCode.Combine(hash, item.GetHashCode())),
            value => value.ToList()));

        builder.HasMany(room => room.Reservations)
            .WithOne()
            .HasForeignKey(reservation => reservation.RoomId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Navigation(room => room.Reservations).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
