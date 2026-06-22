namespace TaskAppNew.ApiService.Services;

using TaskAppNew.ApiService.Models;
using TaskAppNew.Domain.Enums;

public interface ITaskService
{
    Task<IEnumerable<TaskResponse>> GetAllTasksAsync(string? userId = null, TaskCategory? category = null, TaskPriority? priority = null);
    Task<TaskResponse?> GetTaskByIdAsync(string id);
    Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request, string userId);
    Task<TaskResponse?> UpdateTaskAsync(string id, UpdateTaskRequest request, string userId);
    Task<bool> DeleteTaskAsync(string id, string userId);
}
