using WorkSpace.Domain.Exceptions;

namespace WorkSpace.Domain.Entities;

public sealed class Workspace
{
    private readonly List<Room> _rooms = [];

    private Workspace() { }

    private Workspace(string name, string description, string address)
    {
        Name = name;
        Description = description;
        Address = address;
        CreatedAtUtc = DateTimeOffset.UtcNow;
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public bool IsPublished { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public IReadOnlyCollection<Room> Rooms => _rooms.AsReadOnly();

    public static Workspace Create(string name, string description, string address) => new(
        RequireText(name, nameof(name)), RequireText(description, nameof(description)),
        RequireText(address, nameof(address)));

    public void UpdateDetails(string name, string description, string address)
    {
        Name = RequireText(name, nameof(name));
        Description = RequireText(description, nameof(description));
        Address = RequireText(address, nameof(address));
    }

    public void Publish() => IsPublished = true;
    public void Unpublish() => IsPublished = false;

    private static string RequireText(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException($"{parameterName} is required.");
        return value.Trim();
    }
}
