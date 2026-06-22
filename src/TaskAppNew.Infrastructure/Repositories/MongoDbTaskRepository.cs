namespace TaskAppNew.Infrastructure.Repositories;

using MongoDB.Driver;
using TaskAppNew.Domain.Entities;
using TaskAppNew.Domain.Interfaces;

public class MongoDbTaskRepository : ITaskRepository
{
    private readonly IMongoCollection<TaskItem> _tasksCollection;

    public MongoDbTaskRepository(IMongoClient mongoClient)
    {
        // Aspire injeta o IMongoClient configurado
        var database = mongoClient.GetDatabase("taskmanager");
        _tasksCollection = database.GetCollection<TaskItem>("Tasks");
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync()
    {
        return await _tasksCollection.Find(_ => true).ToListAsync();
    }

    public async Task<IEnumerable<TaskItem>> GetAllByUserIdAsync(string userId)
    {
        return await _tasksCollection.Find(t => t.UserId == userId).ToListAsync();
    }

    public async Task<TaskItem?> GetByIdAsync(string id)
    {
        return await _tasksCollection.Find(t => t.Id == id).FirstOrDefaultAsync();
    }

    public async Task<TaskItem> AddAsync(TaskItem task)
    {
        await _tasksCollection.InsertOneAsync(task);
        return task;
    }

    public async Task<TaskItem?> UpdateAsync(string id, TaskItem task)
    {
        var filter = Builders<TaskItem>.Filter.Eq(t => t.Id, id);
        var result = await _tasksCollection.ReplaceOneAsync(filter, task);

        if (result.MatchedCount == 0)
            return null;

        return task;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _tasksCollection.DeleteOneAsync(t => t.Id == id);
        return result.DeletedCount > 0;
    }
}
