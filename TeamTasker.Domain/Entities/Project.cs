using TeamTasker.Domain.Common;

namespace TeamTasker.Domain.Entities;

public class Project : BaseEntity
{
    private Project()
    {
    }

    public Project(string name, string? description, Guid ownerId)
    {
        SetName(name);
        SetDescription(description);

        if (ownerId == Guid.Empty)
        {
            throw new ArgumentException(
                "Project owner ID is required.",
                nameof(ownerId));
        }

        OwnerId = ownerId;
    }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public Guid OwnerId { get; private set; }

    public bool IsArchived { get; private set; }

    public void UpdateDetails(string name, string? description)
    {
        SetName(name);
        SetDescription(description);
        MarkAsUpdated();
    }

    public void Archive()
    {
        if (IsArchived)
        {
            return;
        }

        IsArchived = true;
        MarkAsUpdated();
    }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Project name is required.",
                nameof(name));
        }

        string trimmedName = name.Trim();

        if (trimmedName.Length > 100)
        {
            throw new ArgumentException(
                "Project name cannot exceed 100 characters.",
                nameof(name));
        }

        Name = trimmedName;
    }

    private void SetDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            Description = null;
            return;
        }

        string trimmedDescription = description.Trim();

        if (trimmedDescription.Length > 1000)
        {
            throw new ArgumentException(
                "Project description cannot exceed 1000 characters.",
                nameof(description));
        }

        Description = trimmedDescription;
    }
}