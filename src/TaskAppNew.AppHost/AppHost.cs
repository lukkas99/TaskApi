var builder = DistributedApplication.CreateBuilder(args);

// Add MongoDB container
var mongodb = builder.AddMongoDB("mongodb")
    .WithDataVolume()
    .WithMongoExpress();

var mongoDatabase = mongodb.AddDatabase("taskmanager");

var apiService = builder.AddProject<Projects.TaskAppNew_ApiService>("apiservice")
    .WithReference(mongodb)  // Referência ao servidor MongoDB, não ao database específico
    .WithHttpHealthCheck("/health")
    .WaitFor(mongodb);

// Frontend React - Execute manualmente: cd C:\Users\lxx262\source\repos\task-manager && npm run dev
// Adiciona link no dashboard para fácil acesso
builder.AddNpmApp("react-frontend", @"C:\Users\lxx262\source\repos\task-manager", "dev")
    .WithHttpEndpoint(port: 5173, env: "PORT")
    .WithExternalHttpEndpoints();

builder.Build().Run();
