namespace TaskAppNew.Web;

public class TaskApiClient(HttpClient httpClient)
{
    public async Task<TaskItemDto[]> GetTasksAsync(CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<TaskItemDto[]>("/api/tasks", cancellationToken) ?? [];
    }

    public async Task<TaskItemDto?> GetTaskByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<TaskItemDto>($"/api/tasks/{id}", cancellationToken);
    }

    public async Task<TaskItemDto?> CreateTaskAsync(CreateTaskDto task, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync("/api/tasks", task, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TaskItemDto>(cancellationToken);
    }

    public async Task<TaskItemDto?> UpdateTaskAsync(string id, UpdateTaskDto task, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PutAsJsonAsync($"/api/tasks/{id}", task, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TaskItemDto>(cancellationToken);
    }

    public async Task<bool> DeleteTaskAsync(string id, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.DeleteAsync($"/api/tasks/{id}", cancellationToken);
        return response.IsSuccessStatusCode;
    }
}

public record TaskItemDto(string Id, string Title, bool Done);
public record CreateTaskDto(string Title);
public record UpdateTaskDto(string Title, bool Done);
