using WorkSpace.Domain.Exceptions;

namespace WorkSpace.Domain.Entities;

public sealed class Room
{
    private List<string> _amenities = [];
    private readonly List<Reservation> _reservations = [];

    private Room() { }

    private Room(int workspaceId, string name, int capacity, IEnumerable<string> amenities)
    {
        WorkspaceId = workspaceId;
        Name = name;
        Capacity = capacity;
        _amenities.AddRange(amenities);
        IsAvailable = true;
        CreatedAtUtc = DateTimeOffset.UtcNow;
    }

    public int Id { get; private set; }
    public int WorkspaceId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public int Capacity { get; private set; }
    public bool IsAvailable { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public IReadOnlyCollection<string> Amenities => _amenities.AsReadOnly();
    public IReadOnlyCollection<Reservation> Reservations => _reservations.AsReadOnly();

    public static Room Create(int workspaceId, string name, int capacity, IEnumerable<string>? amenities = null)
    {
        if (workspaceId <= 0)
            throw new DomainException("A workspace is required for the room.");
        if (capacity <= 0)
            throw new DomainException("Room capacity must be greater than zero.");

        var normalizedAmenities = (amenities ?? [])
            .Select(amenity => RequireText(amenity, nameof(amenities)))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        return new Room(workspaceId, RequireText(name, nameof(name)), capacity, normalizedAmenities);
    }

    public void UpdateDetails(string name, int capacity, IEnumerable<string>? amenities = null)
    {
        if (capacity <= 0)
            throw new DomainException("Room capacity must be greater than zero.");
        Name = RequireText(name, nameof(name));
        Capacity = capacity;
        _amenities.Clear();
        _amenities.AddRange((amenities ?? [])
            .Select(amenity => RequireText(amenity, nameof(amenities)))
            .Distinct(StringComparer.OrdinalIgnoreCase));
    }

    public void SetAvailability(bool isAvailable) => IsAvailable = isAvailable;

    private static string RequireText(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException($"{parameterName} is required.");
        return value.Trim();
    }
}
