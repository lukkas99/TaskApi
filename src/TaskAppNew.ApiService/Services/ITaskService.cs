namespace TaskAppNew.ApiService.Services;

using TaskAppNew.ApiService.Models;

public interface ITaskService
{
    Task<IEnumerable<TaskResponse>> GetAllTasksAsync();
    Task<TaskResponse?> GetTaskByIdAsync(string id);
    Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request);
    Task<TaskResponse?> UpdateTaskAsync(string id, UpdateTaskRequest request);
    Task<bool> DeleteTaskAsync(string id);
}
