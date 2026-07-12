using TeamTasker.Domain.Common;
using TeamTasker.Domain.Enums;

namespace TeamTasker.Domain.Entities;

public class TaskItem : BaseEntity
{
    private TaskItem()
    {
    }

    public TaskItem(
        Guid projectId,
        string title,
        string? description,
        TaskPriority priority,
        DateTime? dueDateUtc)
    {
        if (projectId == Guid.Empty)
        {
            throw new ArgumentException(
                "Project ID is required.",
                nameof(projectId));
        }

        ProjectId = projectId;

        SetTitle(title);
        SetDescription(description);
        SetPriority(priority);
        SetDueDate(dueDateUtc);

        Status = TaskItemStatus.Todo;
    }

    public Guid ProjectId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public TaskItemStatus Status { get; private set; }

    public TaskPriority Priority { get; private set; }

    public Guid? AssignedUserId { get; private set; }

    public DateTime? DueDateUtc { get; private set; }

    public void UpdateDetails(
        string title,
        string? description,
        TaskPriority priority,
        DateTime? dueDateUtc)
    {
        SetTitle(title);
        SetDescription(description);
        SetPriority(priority);
        SetDueDate(dueDateUtc);

        MarkAsUpdated();
    }

    public void ChangeStatus(TaskItemStatus status)
    {
        if (!Enum.IsDefined(typeof(TaskItemStatus), status))
        {
            throw new ArgumentOutOfRangeException(
                nameof(status),
                "Invalid task status.");
        }

        if (Status == status)
        {
            return;
        }

        Status = status;
        MarkAsUpdated();
    }

    public void AssignTo(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException(
                "Assigned user ID is required.",
                nameof(userId));
        }

        if (AssignedUserId == userId)
        {
            return;
        }

        AssignedUserId = userId;
        MarkAsUpdated();
    }

    public void Unassign()
    {
        if (AssignedUserId is null)
        {
            return;
        }

        AssignedUserId = null;
        MarkAsUpdated();
    }

    private void SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException(
                "Task title is required.",
                nameof(title));
        }

        string trimmedTitle = title.Trim();

        if (trimmedTitle.Length > 200)
        {
            throw new ArgumentException(
                "Task title cannot exceed 200 characters.",
                nameof(title));
        }

        Title = trimmedTitle;
    }

    private void SetDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            Description = null;
            return;
        }

        string trimmedDescription = description.Trim();

        if (trimmedDescription.Length > 2000)
        {
            throw new ArgumentException(
                "Task description cannot exceed 2000 characters.",
                nameof(description));
        }

        Description = trimmedDescription;
    }

    private void SetPriority(TaskPriority priority)
    {
        if (!Enum.IsDefined(typeof(TaskPriority), priority))
        {
            throw new ArgumentOutOfRangeException(
                nameof(priority),
                "Invalid task priority.");
        }

        Priority = priority;
    }

    private void SetDueDate(DateTime? dueDateUtc)
    {
        DueDateUtc = dueDateUtc;
    }
}