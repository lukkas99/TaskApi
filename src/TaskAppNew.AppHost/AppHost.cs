var builder = DistributedApplication.CreateBuilder(args);

// Add MongoDB container com porta fixa 55430
var mongodb = builder.AddMongoDB("mongodb", port: 55430)
    .WithDataVolume()
    .WithMongoExpress();

var mongoDatabase = mongodb.AddDatabase("taskmanager");

var apiService = builder.AddProject<Projects.TaskAppNew_ApiService>("apiservice")
    .WithReference(mongodb)  // Referência ao servidor MongoDB, não ao database específico
    .WithHttpHealthCheck("/health")
    .WaitFor(mongodb);

// Adiciona link no dashboard para fácil acesso
builder.AddNpmApp("react-frontend", @"C:\Users\lxx262\source\repos\task-manager", "dev")
    .WithHttpEndpoint(port: 5173, env: "PORT")
    .WithExternalHttpEndpoints();

builder.Build().Run();
