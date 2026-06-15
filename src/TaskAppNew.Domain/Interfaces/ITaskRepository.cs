namespace TaskAppNew.Domain.Interfaces;

using TaskAppNew.Domain.Entities;

public interface ITaskRepository
{
    Task<IEnumerable<TaskItem>> GetAllAsync();
    Task<TaskItem?> GetByIdAsync(string id);
    Task<TaskItem> AddAsync(TaskItem task);
    Task<TaskItem?> UpdateAsync(string id, TaskItem task);
    Task<bool> DeleteAsync(string id);
}
