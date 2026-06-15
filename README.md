# TaskAppNew.ApiService

API RESTful para gerenciamento de tarefas (Task Manager) construída com .NET 10 e integrada ao .NET Aspire.

## 🏗️ Arquitetura

Este projeto segue os princípios de **Clean Architecture** e **SOLID**:

```
TaskAppNew.ApiService (API Layer)
├── Controllers/        # REST endpoints
├── Services/          # Application logic
└── Models/            # DTOs (Request/Response)
	 ↓
TaskAppNew.Domain (Domain Layer)
├── Entities/          # Business entities
└── Interfaces/        # Repository contracts
	 ↓
TaskAppNew.Infrastructure (Infrastructure Layer)
└── Repositories/      # Data access implementations
```

## 🚀 Tecnologias

- **.NET 10** - Framework principal
- **ASP.NET Core** - Web API
- **MongoDB** - Banco de dados NoSQL
- **.NET Aspire** - Orquestração e observabilidade
- **OpenAPI** - Documentação da API

## 📦 Dependências

- `Aspire.MongoDB.Driver` - Integração MongoDB com Aspire
- `TaskAppNew.Domain` - Camada de domínio
- `TaskAppNew.Infrastructure` - Camada de infraestrutura
- `TaskAppNew.ServiceDefaults` - Configurações Aspire

## 🔌 Endpoints

### Tasks Controller

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET    | `/api/tasks` | Lista todas as tarefas |
| GET    | `/api/tasks/{id}` | Busca tarefa por ID |
| POST   | `/api/tasks` | Cria nova tarefa |
| PUT    | `/api/tasks/{id}` | Atualiza tarefa existente |
| DELETE | `/api/tasks/{id}` | Remove tarefa |

### Exemplo de Requisições

#### Criar Tarefa
```http
POST /api/tasks
Content-Type: application/json

{
  "title": "Implementar feature X"
}
```

#### Atualizar Tarefa
```http
PUT /api/tasks/676e7c4a8b5e4c001f8d1234
Content-Type: application/json

{
  "title": "Implementar feature X - Completo",
  "done": true
}
```

## 🏃 Como Executar

### Via Aspire (Recomendado)
```bash
# No diretório do AppHost
cd ../TaskAppNew.AppHost
dotnet run
```

Aspire irá:
- ✅ Iniciar MongoDB em container
- ✅ Configurar health checks
- ✅ Fornecer dashboard de observabilidade
- ✅ Gerenciar service discovery

### Standalone
```bash
dotnet run
```

**⚠️ Pré-requisitos**: MongoDB deve estar rodando em `localhost:27017`

## 🔧 Configuração

### Injeção de Dependências (Program.cs)

```csharp
// MongoDB via Aspire
builder.AddMongoDBClient("mongodb");

// Services
builder.Services.AddSingleton<ITaskRepository, MongoDbTaskRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();

// CORS
builder.Services.AddCors(options => {
	options.AddPolicy("AllowFrontend", policy =>
		policy.WithOrigins("http://localhost:5173", "https://localhost:5001")
			  .AllowAnyMethod()
			  .AllowAnyHeader());
});
```

### appsettings.json

```json
{
  "MongoDbSettings": {
	"ConnectionString": "mongodb://localhost:27017",
	"DatabaseName": "TaskManager",
	"TasksCollectionName": "Tasks"
  }
}
```

**Nota**: Quando executado via Aspire, a connection string é injetada automaticamente.

## 🧪 Testando

Use o arquivo `TaskAppNew.http` incluído no projeto:

```bash
# No Visual Studio / VS Code com extensão REST Client
# Abra TaskAppNew.http e execute as requisições
```

Ou use ferramentas como:
- **Bruno** (testes API)
- **Postman**
- **curl**
- **Swagger UI** (disponível em desenvolvimento)

## 📊 Health Checks

```http
GET /health
```

Retorna o status da aplicação e suas dependências (MongoDB).

## 🔐 CORS

Configurado para aceitar requisições de:
- `http://localhost:5173` (Vite/React)
- `https://localhost:5001` (Blazor)

Para adicionar outras origens, edite `Program.cs`:

```csharp
.WithOrigins("https://meuapp.com")
```

## 🐛 Troubleshooting

### MongoDB não conecta

1. Verifique se o MongoDB está rodando:
   ```bash
   Get-Service MongoDB  # Windows
   ```

2. Teste a conexão:
   ```bash
   mongosh mongodb://localhost:27017
   ```

3. Se usando Aspire, verifique o dashboard

### Erros de CORS

Certifique-se de que:
- A política CORS está aplicada **antes** de `MapControllers()`
- A origem do frontend está na lista de origens permitidas

## 📝 Logs

Em desenvolvimento, os logs incluem:
- Requisições HTTP
- Conexões MongoDB
- Erros de validação
- Health check status

## 🎯 Próximas Features

- [ ] Autenticação JWT
- [ ] Paginação nas listagens
- [ ] Filtros e busca
- [ ] Cache com Redis
- [ ] Rate limiting
- [ ] Swagger customizado

## 📚 Referências

- [ASP.NET Core](https://docs.microsoft.com/aspnet/core)
- [.NET Aspire](https://learn.microsoft.com/dotnet/aspire)
- [MongoDB Driver](https://mongodb.github.io/mongo-csharp-driver/)
- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
