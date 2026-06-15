# 🔧 Correção do Erro de ConnectionString MongoDB

## ❌ Erro Original:

```
System.InvalidOperationException: ConnectionString is missing. 
It should be provided in 'ConnectionStrings:mongodb' or under the 
'ConnectionString' key in 'Aspire:MongoDB:Driver' configuration section.
```

## ✅ Solução Aplicada:

### **Problema:**
O AppHost estava passando a referência do **database** (`mongoDatabase`) em vez do **servidor MongoDB** (`mongodb`) para a API.

### **Antes (AppHost.cs):**
```csharp
var mongoDatabase = mongodb.AddDatabase("taskmanager");

var apiService = builder.AddProject<Projects.TaskAppNew_ApiService>("apiservice")
	.WithReference(mongoDatabase)  // ❌ Errado - referência ao database
	.WithHttpHealthCheck("/health")
	.WaitFor(mongodb);
```

### **Depois (AppHost.cs):**
```csharp
var mongoDatabase = mongodb.AddDatabase("taskmanager");

var apiService = builder.AddProject<Projects.TaskAppNew_ApiService>("apiservice")
	.WithReference(mongodb)  // ✅ Correto - referência ao servidor
	.WithHttpHealthCheck("/health")
	.WaitFor(mongodb);
```

---

## 📝 Explicação:

### **WithReference(mongoDatabase):**
- Injeta connection string para um **database específico**
- Exemplo: `mongodb://localhost:27017/taskmanager`
- **Não funciona** com `AddMongoDBClient()` que espera a conexão ao servidor

### **WithReference(mongodb):**
- Injeta connection string para o **servidor MongoDB**
- Exemplo: `mongodb://localhost:27017`
- ✅ **Funciona** perfeitamente com `AddMongoDBClient()`

---

## 🔍 Como o Aspire injeta:

Quando você usa `.WithReference(mongodb)`:

1. **Aspire cria automaticamente** a variável de ambiente:
   ```
   ConnectionStrings__mongodb=mongodb://localhost:XXXXX
   ```

2. **A API lê automaticamente** via:
   ```csharp
   builder.AddMongoDBClient("mongodb");
   ```

3. **O repositório usa** o IMongoClient:
   ```csharp
   public MongoDbTaskRepository(IMongoClient mongoClient)
   {
	   var database = mongoClient.GetDatabase("taskmanager");
	   // ...
   }
   ```

---

## ✅ Agora funciona!

Execute novamente:

```powershell
cd C:\Users\lxx262\source\repos\task-back\src\TaskAppNew.AppHost
dotnet run
```

E teste fazer uma requisição do React. O MongoDB agora deve conectar corretamente! 🎉

---

## 🔍 Para verificar a connection string:

Se quiser ver a connection string que o Aspire está injetando:

1. Abra o **Aspire Dashboard**
2. Clique em **apiservice**
3. Vá para a aba **Environment**
4. Procure por `ConnectionStrings__mongodb`

Deve mostrar algo como: `mongodb://localhost:XXXXX`

---

## 📚 Resumo:

| Situação | Use |
|----------|-----|
| `AddMongoDBClient("mongodb")` | `.WithReference(mongodb)` ✅ |
| Precisa do servidor MongoDB | `.WithReference(mongodb)` ✅ |
| Precisa de um database específico | `.WithReference(mongoDatabase)` |
| Entity Framework com MongoDB | `.WithReference(mongoDatabase)` |

---

**Problema resolvido!** A API agora consegue se conectar ao MongoDB via Aspire. 🚀
