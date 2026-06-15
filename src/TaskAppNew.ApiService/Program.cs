using TaskAppNew.ApiService.Services;
using TaskAppNew.Domain.Interfaces;
using TaskAppNew.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add MongoDB from Aspire
builder.AddMongoDBClient("mongodb");

// Add services to the container.
builder.Services.AddProblemDetails();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add Controllers
builder.Services.AddControllers();

// Dependency Injection
builder.Services.AddSingleton<ITaskRepository, MongoDbTaskRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();

// CORS - Permite requisições do frontend React
var allowedOrigins = builder.Configuration.GetSection("CorsSettings:AllowedOrigins").Get<string[]>() 
    ?? new[] { "http://localhost:5173", "http://localhost:3000" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// CORS deve vir antes de MapControllers
app.UseCors("AllowFrontend");

// Map Controllers
app.MapControllers();

app.MapDefaultEndpoints();

app.Run();
