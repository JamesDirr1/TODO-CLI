using Todo.Core.Exceptions;

namespace Todo.Core;

public class TodoTask
{
    public const int MaxTitleLength = 200;

    public TodoTask(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainValidationException(
                "Title cannot be empty or whitespace.");
        }

        if (title.Length > MaxTitleLength)
        {
            throw new DomainValidationException(
                $"Title cannot be longer than {MaxTitleLength} characters.");
        }

        Title = title;
        Status = TodoTaskStatus.Open;
    }

    public int Id { get; private set; }
    public string Title { get; private set; }
    public TodoTaskStatus Status { get; private set; }

    public void Complete()
    {
        if (Status != TodoTaskStatus.Completed)
        {
            Status = TodoTaskStatus.Completed;
        }
    }
}