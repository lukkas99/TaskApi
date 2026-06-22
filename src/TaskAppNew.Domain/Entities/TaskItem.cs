namespace TaskAppNew.Domain.Entities;

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using TaskAppNew.Domain.Enums;

public class TaskItem
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("title")]
    public string Title { get; private set; } = string.Empty;

    [BsonElement("done")]
    public bool Done { get; private set; }

    [BsonElement("category")]
    public TaskCategory Category { get; private set; }

    [BsonElement("priority")]
    public TaskPriority Priority { get; private set; }

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; private set; }

    [BsonElement("updatedAt")]
    public DateTime UpdatedAt { get; private set; }

    [BsonElement("userId")]
    public string UserId { get; set; } = string.Empty;

    public TaskItem(string title, TaskCategory category = TaskCategory.Other, TaskPriority priority = TaskPriority.Medium)
    {
        Title = title;
        Done = false;
        Category = category;
        Priority = priority;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsDone()
    {
        Done = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsNotDone()
    {
        Done = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));

        Title = title;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateCategory(TaskCategory category)
    {
        Category = category;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePriority(TaskPriority priority)
    {
        Priority = priority;
        UpdatedAt = DateTime.UtcNow;
    }
}
