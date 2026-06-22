namespace TaskAppNew.ApiService.Services;

using TaskAppNew.ApiService.Models;
using TaskAppNew.Domain.Entities;
using TaskAppNew.Domain.Interfaces;
using TaskAppNew.Domain.Enums;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TaskResponse>> GetAllTasksAsync(string? userId = null, TaskCategory? category = null, TaskPriority? priority = null)
    {
        var tasks = userId != null 
            ? await _repository.GetAllByUserIdAsync(userId)
            : await _repository.GetAllAsync();

        if (category.HasValue)
            tasks = tasks.Where(t => t.Category == category.Value);

        if (priority.HasValue)
            tasks = tasks.Where(t => t.Priority == priority.Value);

        return tasks.Select(MapToResponse);
    }

    public async Task<TaskResponse?> GetTaskByIdAsync(string id)
    {
        var task = await _repository.GetByIdAsync(id);
        return task is not null ? MapToResponse(task) : null;
    }

    public async Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request, string userId)
    {
        var task = new TaskItem(request.Title, request.Category, request.Priority)
        {
            UserId = userId
        };
        var createdTask = await _repository.AddAsync(task);
        return MapToResponse(createdTask);
    }

    public async Task<TaskResponse?> UpdateTaskAsync(string id, UpdateTaskRequest request, string userId)
    {
        var existingTask = await _repository.GetByIdAsync(id);
        if (existingTask is null)
            return null;

        // Verifica se a task pertence ao usuário
        if (existingTask.UserId != userId)
            throw new UnauthorizedAccessException("Você não tem permissão para atualizar esta tarefa");

        existingTask.UpdateTitle(request.Title);
        existingTask.UpdateCategory(request.Category);
        existingTask.UpdatePriority(request.Priority);

        if (request.Done)
            existingTask.MarkAsDone();
        else
            existingTask.MarkAsNotDone();

        var updatedTask = await _repository.UpdateAsync(id, existingTask);
        return updatedTask is not null ? MapToResponse(updatedTask) : null;
    }

    public async Task<bool> DeleteTaskAsync(string id, string userId)
    {
        var existingTask = await _repository.GetByIdAsync(id);
        if (existingTask is null)
            return false;

        // Verifica se a task pertence ao usuário
        if (existingTask.UserId != userId)
            throw new UnauthorizedAccessException("Você não tem permissão para excluir esta tarefa");

        return await _repository.DeleteAsync(id);
    }

    private static TaskResponse MapToResponse(TaskItem task)
    {
        return new TaskResponse(task.Id!, task.Title, task.Done, task.Category, task.Priority);
    }
}
