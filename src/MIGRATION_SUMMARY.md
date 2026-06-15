# Migração TaskApi → TaskAppNew

## ✅ Migração Concluída com Sucesso!

### Estrutura Final (Clean Architecture + Aspire)

```
task-back/src/
├── TaskAppNew.Domain/              # Camada de Domínio
│   ├── Entities/
│   │   └── TaskItem.cs            # Entidade Task com lógica de negócio
│   └── Interfaces/
│       └── ITaskRepository.cs     # Contrato do repositório
│
├── TaskAppNew.Infrastructure/      # Camada de Infraestrutura
│   ├── Configuration/
│   │   └── MongoDbSettings.cs     # (Mantido para compatibilidade)
│   └── Repositories/
│       └── MongoDbTaskRepository.cs  # Implementação MongoDB
│
├── TaskAppNew.ApiService/          # Camada de API
│   ├── Controllers/
│   │   └── TasksController.cs     # Controller REST
│   ├── Models/
│   │   ├── TaskResponse.cs        # DTO de resposta
│   │   ├── CreateTaskRequest.cs   # DTO de criação
│   │   └── UpdateTaskRequest.cs   # DTO de atualização
│   ├── Services/
│   │   ├── ITaskService.cs        # Interface do serviço
│   │   └── TaskService.cs         # Lógica de aplicação
│   ├── Program.cs                 # Configuração da API
│   └── appsettings.json           # Configurações
│
├── TaskAppNew.AppHost/             # Orquestrador Aspire
│   └── AppHost.cs                 # Configuração de containers e serviços
│
├── TaskAppNew.Web/                 # Frontend Blazor
│   └── ...
│
└── TaskAppNew.ServiceDefaults/     # Configurações compartilhadas
	└── ...
```

## 📦 Pacotes Adicionados

### TaskAppNew.Domain
- `MongoDB.Bson` (3.9.0) - Para atributos de mapeamento

### TaskAppNew.Infrastructure
- `MongoDB.Driver` (3.9.0) - Driver oficial do MongoDB
- Referência: `TaskAppNew.Domain`

### TaskAppNew.ApiService
- `Aspire.MongoDB.Driver` (13.4.4) - Integração Aspire
- Referência: `TaskAppNew.Domain`
- Referência: `TaskAppNew.Infrastructure`

### TaskAppNew.AppHost
- `Aspire.Hosting.MongoDB` (13.4.4) - Hosting MongoDB no Aspire

## 🔄 Alterações Principais

### 1. **Separação em Camadas**
   - ✅ Domain: Entidades e interfaces (sem dependências)
   - ✅ Infrastructure: Repositórios e acesso a dados
   - ✅ ApiService: Controllers, Services e DTOs

### 2. **Integração Aspire**
   - ✅ MongoDB gerenciado pelo AppHost
   - ✅ Injeção automática de `IMongoClient`
   - ✅ Configuração centralizada
   - ✅ Health checks automáticos

### 3. **Namespaces Atualizados**
   - `TaskApi.*` → `TaskAppNew.*`

## 🚀 Como Executar

### Opção 1: Via Aspire (Recomendado)
```bash
cd C:\Users\lxx262\source\repos\task-back\src\TaskAppNew.AppHost
dotnet run
```

O Aspire irá:
- Iniciar container MongoDB automaticamente
- Configurar a API
- Disponibilizar MongoExpress para visualização
- Iniciar o frontend Blazor

### Opção 2: API Standalone
```bash
cd C:\Users\lxx262\source\repos\task-back\src\TaskAppNew.ApiService
dotnet run
```

**Nota:** MongoDB precisa estar rodando localmente na porta 27017.

## 📝 Endpoints da API

```
GET    /api/tasks          # Lista todas as tasks
POST   /api/tasks          # Cria uma nova task
GET    /api/tasks/{id}     # Busca task por ID
PUT    /api/tasks/{id}     # Atualiza uma task
DELETE /api/tasks/{id}     # Remove uma task
```

## 🔧 Configuração MongoDB

### Via Aspire (Automático)
O AppHost configura automaticamente:
- Container MongoDB
- Database: `taskmanager`
- Collection: `Tasks`
- MongoExpress UI

### Manual (appsettings.json)
```json
{
  "MongoDbSettings": {
	"ConnectionString": "mongodb://localhost:27017",
	"DatabaseName": "TaskManager",
	"TasksCollectionName": "Tasks"
  }
}
```

## ✨ Melhorias Implementadas

1. **Clean Architecture**: Separação clara de responsabilidades
2. **Dependency Injection**: Inversão de controle com interfaces
3. **SOLID Principles**: Código mais testável e manutenível
4. **Aspire Integration**: Orquestração moderna de serviços
5. **Health Checks**: Monitoramento de saúde dos serviços
6. **CORS Configurado**: Pronto para integração com frontend

## 🎯 Próximos Passos Recomendados

1. **Testes Unitários**: Criar projetos de testes
   - TaskAppNew.Domain.Tests
   - TaskAppNew.Infrastructure.Tests
   - TaskAppNew.ApiService.Tests

2. **Integração Frontend**: Conectar o Blazor (TaskAppNew.Web) com a API

3. **Validações**: Adicionar FluentValidation nos DTOs

4. **Autenticação**: Implementar JWT ou Identity

5. **Cache**: Adicionar Redis via Aspire

6. **Logs Estruturados**: Serilog + OpenTelemetry

## 📚 Referências

- Estrutura baseada em: `gcp-formula`
- Clean Architecture
- .NET 10 + Aspire 13.4
- MongoDB Driver 3.9

---

**Status**: ✅ Compilação bem-sucedida
**Data**: 2026-06-15
**Avisos**: Apenas warnings de vulnerabilidades em pacotes de dependências (OpenTelemetry, MessagePack)
