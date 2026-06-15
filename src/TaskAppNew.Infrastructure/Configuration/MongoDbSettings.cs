namespace TaskAppNew.Infrastructure.Configuration;

public class MongoDbSettings
{
    public string ConnectionString { get; set; } = "mongodb://localhost:27017";
    public string DatabaseName { get; set; } = "TaskManager";
    public string TasksCollectionName { get; set; } = "Tasks";
}
