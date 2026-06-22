namespace TaskAppNew.ApiService.Models;

using TaskAppNew.Domain.Enums;

public record UpdateTaskRequest(string Title, bool Done, TaskCategory Category, TaskPriority Priority);
