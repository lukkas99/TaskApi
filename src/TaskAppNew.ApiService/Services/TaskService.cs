namespace TaskAppNew.ApiService.Services;

using TaskAppNew.ApiService.Models;
using TaskAppNew.Domain.Entities;
using TaskAppNew.Domain.Interfaces;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TaskResponse>> GetAllTasksAsync()
    {
        var tasks = await _repository.GetAllAsync();
        return tasks.Select(MapToResponse);
    }

    public async Task<TaskResponse?> GetTaskByIdAsync(string id)
    {
        var task = await _repository.GetByIdAsync(id);
        return task is not null ? MapToResponse(task) : null;
    }

    public async Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request)
    {
        var task = new TaskItem(request.Title);
        var createdTask = await _repository.AddAsync(task);
        return MapToResponse(createdTask);
    }

    public async Task<TaskResponse?> UpdateTaskAsync(string id, UpdateTaskRequest request)
    {
        var existingTask = await _repository.GetByIdAsync(id);
        if (existingTask is null)
            return null;

        existingTask.UpdateTitle(request.Title);

        if (request.Done)
            existingTask.MarkAsDone();
        else
            existingTask.MarkAsNotDone();

        var updatedTask = await _repository.UpdateAsync(id, existingTask);
        return updatedTask is not null ? MapToResponse(updatedTask) : null;
    }

    public async Task<bool> DeleteTaskAsync(string id)
    {
        return await _repository.DeleteAsync(id);
    }

    private static TaskResponse MapToResponse(TaskItem task)
    {
        return new TaskResponse(task.Id!, task.Title, task.Done);
    }
}
