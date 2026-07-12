using TeamTasker.Domain.Common;

namespace TeamTasker.Domain.Entities;

public class Comment : BaseEntity
{
    private Comment()
    {
    }

    public Comment(
        Guid taskItemId,
        Guid authorId,
        string content)
    {
        if (taskItemId == Guid.Empty)
        {
            throw new ArgumentException(
                "Task item ID is required.",
                nameof(taskItemId));
        }

        if (authorId == Guid.Empty)
        {
            throw new ArgumentException(
                "Comment author ID is required.",
                nameof(authorId));
        }

        TaskItemId = taskItemId;
        AuthorId = authorId;
        Content = ValidateAndNormalizeContent(content);
    }

    public Guid TaskItemId { get; private set; }

    public Guid AuthorId { get; private set; }

    public string Content { get; private set; } = string.Empty;

    public void UpdateContent(string content)
    {
        string normalizedContent =
            ValidateAndNormalizeContent(content);

        if (Content == normalizedContent)
        {
            return;
        }

        Content = normalizedContent;
        MarkAsUpdated();
    }

    private static string ValidateAndNormalizeContent(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException(
                "Comment content is required.",
                nameof(content));
        }

        string trimmedContent = content.Trim();

        if (trimmedContent.Length > 2000)
        {
            throw new ArgumentException(
                "Comment content cannot exceed 2000 characters.",
                nameof(content));
        }

        return trimmedContent;
    }
}