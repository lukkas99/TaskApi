namespace TaskAppNew.Infrastructure.Repositories;

using MongoDB.Driver;
using TaskAppNew.Domain.Entities;
using TaskAppNew.Domain.Interfaces;

public class MongoDbUserRepository : IUserRepository
{
    private readonly IMongoCollection<User> _usersCollection;

    public MongoDbUserRepository(IMongoClient mongoClient)
    {
        var database = mongoClient.GetDatabase("taskmanager");
        _usersCollection = database.GetCollection<User>("Users");

        // Criar índice único no email
        var indexKeysDefinition = Builders<User>.IndexKeys.Ascending(u => u.Email);
        var indexOptions = new CreateIndexOptions { Unique = true };
        var indexModel = new CreateIndexModel<User>(indexKeysDefinition, indexOptions);
        _usersCollection.Indexes.CreateOneAsync(indexModel);
    }

    public async Task<User?> GetByIdAsync(string id)
    {
        return await _usersCollection.Find(u => u.Id == id).FirstOrDefaultAsync();
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _usersCollection.Find(u => u.Email == email).FirstOrDefaultAsync();
    }

    public async Task<User> AddAsync(User user)
    {
        await _usersCollection.InsertOneAsync(user);
        return user;
    }

    public async Task<User?> UpdateAsync(string id, User user)
    {
        var filter = Builders<User>.Filter.Eq(u => u.Id, id);
        var result = await _usersCollection.ReplaceOneAsync(filter, user);

        if (result.MatchedCount == 0)
            return null;

        return user;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _usersCollection.DeleteOneAsync(u => u.Id == id);
        return result.DeletedCount > 0;
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        var count = await _usersCollection.CountDocumentsAsync(u => u.Email == email);
        return count > 0;
    }
}
