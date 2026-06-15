# 🔌 Integração React Frontend com API .NET

## ✅ Configuração CORS

A API está configurada para aceitar requisições do seu app React.

### **Origens permitidas (appsettings.json):**
```json
"CorsSettings": {
  "AllowedOrigins": [
	"http://localhost:5173",   // Vite (padrão)
	"http://localhost:3000",   // Create React App (padrão)
	"https://localhost:5173",
	"https://localhost:3000"
  ]
}
```

Se o seu React estiver em outra porta, adicione no array `AllowedOrigins`.

---

## 🚀 Como executar a API

### **Opção 1: Via Aspire (Recomendado)**
```powershell
cd C:\Users\lxx262\source\repos\task-back\src\TaskAppNew.AppHost
dotnet run
```

O Aspire Dashboard abrirá mostrando:
- **apiservice** - Anote a URL (ex: `http://localhost:5064`)
- **mongodb** - Container gerenciado automaticamente

### **Opção 2: API standalone**
```powershell
cd C:\Users\lxx262\source\repos\task-back\src\TaskAppNew.ApiService
dotnet run
```

MongoDB precisa estar rodando localmente em `mongodb://localhost:27017`

---

## 📡 Endpoints da API

Base URL: `http://localhost:5064` (ou a porta exibida pelo Aspire)

### **Tasks:**
| Método | Endpoint | Body | Descrição |
|--------|----------|------|-----------|
| GET | `/api/tasks` | - | Lista todas as tarefas |
| GET | `/api/tasks/{id}` | - | Busca tarefa por ID |
| POST | `/api/tasks` | `{"title": "string"}` | Cria nova tarefa |
| PUT | `/api/tasks/{id}` | `{"title": "string", "done": boolean}` | Atualiza tarefa |
| DELETE | `/api/tasks/{id}` | - | Remove tarefa |

### **Health Check:**
| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/health` | Status da API e MongoDB |

---

## 📦 Exemplo de integração React

### **1. Instalar Axios (ou use fetch nativo)**
```bash
npm install axios
```

### **2. Criar serviço de API (`src/services/taskApi.js`):**

```javascript
import axios from 'axios';

// URL base da API (ajuste conforme necessário)
const API_BASE_URL = 'http://localhost:5064';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
	'Content-Type': 'application/json',
  },
});

export const taskApi = {
  // GET /api/tasks - Lista todas as tarefas
  getTasks: async () => {
	const response = await api.get('/api/tasks');
	return response.data;
  },

  // GET /api/tasks/{id} - Busca tarefa por ID
  getTaskById: async (id) => {
	const response = await api.get(`/api/tasks/${id}`);
	return response.data;
  },

  // POST /api/tasks - Cria nova tarefa
  createTask: async (title) => {
	const response = await api.post('/api/tasks', { title });
	return response.data;
  },

  // PUT /api/tasks/{id} - Atualiza tarefa
  updateTask: async (id, title, done) => {
	const response = await api.put(`/api/tasks/${id}`, { title, done });
	return response.data;
  },

  // DELETE /api/tasks/{id} - Remove tarefa
  deleteTask: async (id) => {
	await api.delete(`/api/tasks/${id}`);
  },
};

export default taskApi;
```

### **3. Exemplo de componente React (`src/components/TaskList.jsx`):**

```jsx
import React, { useState, useEffect } from 'react';
import { taskApi } from '../services/taskApi';

function TaskList() {
  const [tasks, setTasks] = useState([]);
  const [newTaskTitle, setNewTaskTitle] = useState('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  // Carrega tarefas ao montar o componente
  useEffect(() => {
	loadTasks();
  }, []);

  const loadTasks = async () => {
	try {
	  setLoading(true);
	  setError(null);
	  const data = await taskApi.getTasks();
	  setTasks(data);
	} catch (err) {
	  setError('Erro ao carregar tarefas: ' + err.message);
	} finally {
	  setLoading(false);
	}
  };

  const handleAddTask = async (e) => {
	e.preventDefault();
	if (!newTaskTitle.trim()) return;

	try {
	  await taskApi.createTask(newTaskTitle.trim());
	  setNewTaskTitle('');
	  loadTasks(); // Recarrega lista
	} catch (err) {
	  setError('Erro ao adicionar tarefa: ' + err.message);
	}
  };

  const handleToggleTask = async (task) => {
	try {
	  await taskApi.updateTask(task.id, task.title, !task.done);
	  loadTasks();
	} catch (err) {
	  setError('Erro ao atualizar tarefa: ' + err.message);
	}
  };

  const handleDeleteTask = async (id) => {
	try {
	  await taskApi.deleteTask(id);
	  loadTasks();
	} catch (err) {
	  setError('Erro ao excluir tarefa: ' + err.message);
	}
  };

  if (loading) return <div>Carregando...</div>;
  if (error) return <div style={{ color: 'red' }}>{error}</div>;

  return (
	<div>
	  <h1>📋 Minhas Tarefas</h1>

	  {/* Formulário de adicionar */}
	  <form onSubmit={handleAddTask}>
		<input
		  type="text"
		  value={newTaskTitle}
		  onChange={(e) => setNewTaskTitle(e.target.value)}
		  placeholder="Digite uma nova tarefa..."
		/>
		<button type="submit">Adicionar</button>
	  </form>

	  {/* Lista de tarefas */}
	  <ul>
		{tasks.map((task) => (
		  <li key={task.id}>
			<input
			  type="checkbox"
			  checked={task.done}
			  onChange={() => handleToggleTask(task)}
			/>
			<span style={{ textDecoration: task.done ? 'line-through' : 'none' }}>
			  {task.title}
			</span>
			<button onClick={() => handleDeleteTask(task.id)}>🗑️</button>
		  </li>
		))}
	  </ul>

	  {/* Estatísticas */}
	  <div>
		Total: {tasks.length} | 
		Concluídas: {tasks.filter(t => t.done).length} | 
		Pendentes: {tasks.filter(t => !t.done).length}
	  </div>
	</div>
  );
}

export default TaskList;
```

---

## 🔧 Variáveis de ambiente (opcional)

### **Criar `.env` no projeto React:**
```env
REACT_APP_API_URL=http://localhost:5064
```

### **Usar no código:**
```javascript
const API_BASE_URL = process.env.REACT_APP_API_URL || 'http://localhost:5064';
```

---

## 🧪 Testar a integração

### **1. Inicie a API:**
```powershell
cd C:\Users\lxx262\source\repos\task-back\src\TaskAppNew.AppHost
dotnet run
```

### **2. Anote a URL da API no Aspire Dashboard**
Exemplo: `http://localhost:5064`

### **3. Inicie seu React app:**
```bash
# No diretório do seu projeto React
npm start
# ou
npm run dev
```

### **4. Teste endpoints via browser console:**
```javascript
// Testar no console do navegador
fetch('http://localhost:5064/api/tasks')
  .then(res => res.json())
  .then(data => console.log(data));
```

---

## 🐛 Troubleshooting

### **Erro de CORS:**
```
Access to fetch at 'http://localhost:5064/api/tasks' from origin 'http://localhost:5173' has been blocked by CORS policy
```

**Solução:**
1. Verifique se a origem está em `appsettings.json` → `CorsSettings:AllowedOrigins`
2. Adicione sua porta se for diferente
3. Reinicie a API

### **Erro "Failed to fetch":**
- Verifique se a API está rodando
- Confirme a URL correta (Aspire pode mudar a porta)
- Verifique health check: `http://localhost:5064/health`

### **MongoDB não conecta:**
```powershell
# Verificar se MongoDB está rodando
Get-Service MongoDB

# Se não estiver, executar via Aspire (gerencia automaticamente)
cd TaskAppNew.AppHost
dotnet run
```

---

## 📝 Estrutura de dados (TypeScript)

Se estiver usando TypeScript no React:

```typescript
// src/types/task.ts
export interface Task {
  id: string;
  title: string;
  done: boolean;
}

export interface CreateTaskRequest {
  title: string;
}

export interface UpdateTaskRequest {
  title: string;
  done: boolean;
}
```

---

## ✅ Checklist de integração:

- [x] CORS configurado na API
- [x] Endpoints documentados
- [x] Exemplo de serviço React fornecido
- [x] Exemplo de componente fornecido
- [x] Health check disponível
- [x] MongoDB containerizado
- [ ] React app criado/configurado (você faz)
- [ ] Axios instalado (você faz)
- [ ] URL da API configurada (você ajusta)

---

## 🎯 Próximos passos:

1. **Execute a API** via Aspire
2. **Copie o serviço `taskApi.js`** para seu projeto React
3. **Ajuste a `API_BASE_URL`** com a porta correta
4. **Crie seus componentes** usando o exemplo acima
5. **Teste** a comunicação

---

**A API está pronta para receber requisições do seu React app!** 🚀

Se precisar de uma porta específica no CORS ou ajuda com algum erro, é só avisar!
