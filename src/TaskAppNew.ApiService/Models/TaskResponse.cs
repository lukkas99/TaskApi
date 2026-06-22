namespace TaskAppNew.ApiService.Models;

using TaskAppNew.Domain.Enums;

public record TaskResponse(string Id, string Title, bool Done, TaskCategory Category, TaskPriority Priority);
