# 🚀 Guia de Execução - Backend .NET + Frontend React

## ✅ Configuração Atual

O Aspire AppHost foi configurado para executar apenas:
- **MongoDB** (container)
- **MongoExpress** (UI do MongoDB)
- **API Service** (backend .NET)

O **frontend React** deve ser executado **separadamente**.

---

## 📋 Passo a Passo

### **1. Iniciar o Backend (API + MongoDB)**

**Terminal 1 (PowerShell):**
```powershell
cd C:\Users\lxx262\source\repos\task-back\src\TaskAppNew.AppHost
dotnet run
```

✅ **O que vai acontecer:**
- Aspire Dashboard abrirá automaticamente no navegador
- MongoDB será iniciado em container
- MongoExpress estará disponível (UI para ver os dados)
- API estará rodando (anote a URL, ex: `http://localhost:5064`)

✅ **Verifique no Dashboard:**
- `mongodb` - Status: Running
- `mongoexpress` - Link clicável
- `apiservice` - Status: Running (anote a URL)

---

### **2. Atualizar a URL da API no React**

**No seu projeto React** (`C:\Users\lxx262\source\repos\task-manager`):

#### **Opção A: Variável de ambiente (.env)**
Crie/edite `.env` na raiz do projeto React:

```env
VITE_API_URL=http://localhost:5064
```

**No código:**
```javascript
const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5064';
```

#### **Opção B: Configuração direta**
No arquivo de serviço da API (ex: `src/services/taskApi.js`):

```javascript
const API_BASE_URL = 'http://localhost:5064'; // <-- Coloque a URL do Dashboard
```

---

### **3. Iniciar o Frontend React**

**Terminal 2 (PowerShell):**
```powershell
cd C:\Users\lxx262\source\repos\task-manager
npm run dev
```

✅ **O que vai acontecer:**
- Vite iniciará em `http://localhost:5173`
- Frontend estará pronto para uso

---

### **4. Testar a Integração**

1. **Abra o React:** `http://localhost:5173`
2. **Teste a API:** O frontend deve conseguir criar/listar/atualizar/deletar tasks
3. **Veja os dados:** Acesse o MongoExpress pelo Aspire Dashboard

---

## 🔧 Troubleshooting

### **Erro: CORS blocked**
```
Access to fetch at 'http://localhost:5064/api/tasks' from origin 'http://localhost:5173' 
has been blocked by CORS policy
```

**Solução:**
O CORS já está configurado para `http://localhost:5173`. Verifique se:
1. A API está rodando
2. A URL está correta no React
3. Reinicie a API se mudou o CORS

---

### **Erro: Failed to fetch / Network Error**

**Causas possíveis:**
1. API não está rodando
2. URL incorreta no React
3. MongoDB não iniciou

**Verificação:**
```powershell
# Teste manual no navegador ou PowerShell
curl http://localhost:5064/health
# Deve retornar: Healthy
```

---

### **MongoDB não conecta**

O Aspire gerencia automaticamente, mas se houver problema:

1. Verifique no Dashboard se `mongodb` está "Running"
2. Reinicie o AppHost
3. Verifique logs no Dashboard

---

### **Porta diferente no Aspire**

O Aspire pode usar portas dinâmicas. Sempre:
1. Verifique a URL no **Aspire Dashboard** após `dotnet run`
2. Atualize a `API_BASE_URL` no React se necessário

---

## 📝 Fluxo Completo

```
┌─────────────────────────────────────┐
│ Terminal 1: Backend                 │
│ cd task-back/src/TaskAppNew.AppHost │
│ dotnet run                          │
│                                     │
│ ✓ MongoDB container                 │
│ ✓ MongoExpress                      │
│ ✓ API http://localhost:5064         │
└─────────────────────────────────────┘
				 ↕ HTTP
┌─────────────────────────────────────┐
│ Terminal 2: Frontend                │
│ cd task-manager                     │
│ npm run dev                         │
│                                     │
│ ✓ React http://localhost:5173       │
└─────────────────────────────────────┘
```

---

## 🎯 Endpoints Disponíveis

### **API (Backend)**
| Endpoint | URL |
|----------|-----|
| Health Check | `http://localhost:5064/health` |
| Get Tasks | `http://localhost:5064/api/tasks` |
| Create Task | `http://localhost:5064/api/tasks` (POST) |
| Update Task | `http://localhost:5064/api/tasks/{id}` (PUT) |
| Delete Task | `http://localhost:5064/api/tasks/{id}` (DELETE) |

### **MongoDB UI**
| Endpoint | Descrição |
|----------|-----------|
| MongoExpress | Link no Aspire Dashboard |

### **Frontend**
| Endpoint | URL |
|----------|-----|
| React App | `http://localhost:5173` |

---

## 🔄 Workflow de Desenvolvimento

### **Durante o desenvolvimento:**

1. **Deixe o Terminal 1 rodando** (Backend/Aspire)
2. **Deixe o Terminal 2 rodando** (React)
3. Faça alterações no React - Hot reload automático
4. Faça alterações na API - Reinicie o AppHost se necessário

### **Para parar:**

**Terminal 1:** `Ctrl+C` (para o Aspire + MongoDB + API)  
**Terminal 2:** `Ctrl+C` (para o React)

---

## ⚙️ Configurações Importantes

### **CORS (já configurado)**
`TaskAppNew.ApiService/appsettings.json`:
```json
"CorsSettings": {
  "AllowedOrigins": [
	"http://localhost:5173",   // Vite
	"http://localhost:3000"    // CRA
  ]
}
```

### **MongoDB (gerenciado pelo Aspire)**
- Container automático
- Database: `taskmanager`
- Collection: `Tasks`
- Dados persistem em volume

---

## 📚 Arquivos de Documentação

| Arquivo | Descrição |
|---------|-----------|
| `MIGRATION_SUMMARY.md` | Resumo da migração do projeto antigo |
| `REACT_INTEGRATION.md` | Guia completo de integração React |
| `TaskAppNew.ApiService/README.md` | Documentação da API |
| `RUN_GUIDE.md` | Este arquivo |

---

## ✅ Checklist de Execução

Antes de começar:
- [ ] .NET 10 SDK instalado
- [ ] Node.js instalado
- [ ] Docker Desktop rodando (para MongoDB via Aspire)

Para executar:
- [ ] Terminal 1: `dotnet run` no AppHost
- [ ] Aspire Dashboard abriu
- [ ] MongoDB está "Running"
- [ ] API está "Running" e Healthy
- [ ] Anotou a URL da API
- [ ] Atualizou `API_BASE_URL` no React (se necessário)
- [ ] Terminal 2: `npm run dev` no projeto React
- [ ] React abriu em `http://localhost:5173`
- [ ] Frontend consegue fazer requisições

---

## 🎉 Pronto!

Agora você tem:
- ✅ Backend .NET rodando via Aspire
- ✅ MongoDB containerizado
- ✅ Frontend React separado
- ✅ CORS configurado
- ✅ API REST funcional

**Dúvidas?** Verifique os logs no Aspire Dashboard ou no terminal do React.
