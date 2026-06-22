namespace TaskAppNew.ApiService.Models;

using TaskAppNew.Domain.Enums;

public record CreateTaskRequest(string Title, TaskCategory Category = TaskCategory.Other, TaskPriority Priority = TaskPriority.Medium);
