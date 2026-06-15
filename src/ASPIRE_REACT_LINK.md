# ✅ Configuração Final - Aspire com Link para React

## 🎯 O que foi feito:

Adicionei o **frontend React ao Aspire Dashboard** como referência.

### **Benefícios:**
- ✅ Link clicável no Dashboard para `http://localhost:5173`
- ✅ Visualização centralizada de todos os serviços
- ✅ React continua sendo executado manualmente (você mantém o controle)

---

## 🚀 Como usar:

### **1. Inicie o Aspire (Backend + MongoDB)**

**Terminal 1:**
```powershell
cd C:\Users\lxx262\source\repos\task-back\src\TaskAppNew.AppHost
dotnet run
```

**O Dashboard mostrará:**
- `mongodb` - Container MongoDB
- `mongoexpress` - UI do MongoDB
- `apiservice` - API .NET (ex: http://localhost:5064)
- `react-frontend` - Link para http://localhost:5173 ⭐

---

### **2. Inicie o React manualmente**

**Terminal 2:**
```powershell
cd C:\Users\lxx262\source\repos\task-manager
npm run dev
```

O Vite iniciará normalmente em `http://localhost:5173`

---

### **3. Acesse o Dashboard**

No Aspire Dashboard você verá:

```
┌─────────────────────────────────────────┐
│ Resources                               │
├─────────────────────────────────────────┤
│ mongodb          Running                │
│ mongoexpress     http://localhost:8081  │ ← Clique
│ apiservice       http://localhost:5064  │ ← Clique
│ react-frontend   http://localhost:5173  │ ← Clique ⭐
└─────────────────────────────────────────┘
```

**Agora você pode clicar em `react-frontend`** no Dashboard para abrir o React!

---

## 💡 Como funciona:

O Aspire:
- **NÃO** inicia o React automaticamente
- **SIM** mostra o link no Dashboard
- Você continua executando `npm run dev` manualmente
- O link aparece mesmo se o React não estiver rodando

---

## 🔧 Se o caminho do React for diferente:

Edite `TaskAppNew.AppHost/AppHost.cs` (linha 16):

```csharp
builder.AddNpmApp("react-frontend", @"C:\Users\lxx262\source\repos\task-manager", "dev")
	//                              ↑ Ajuste o caminho aqui
	.WithHttpEndpoint(port: 5173, env: "PORT")
	.WithExternalHttpEndpoints();
```

---

## 📋 Workflow Completo:

```
1. Terminal 1: dotnet run (AppHost)
   ✓ Dashboard abre
   ✓ MongoDB inicia
   ✓ API inicia
   ✓ Link do React aparece

2. Terminal 2: npm run dev (React)
   ✓ Vite inicia em localhost:5173

3. Dashboard:
   ✓ Clique em "react-frontend" → Abre o app
   ✓ Clique em "apiservice" → Abre a API
   ✓ Clique em "mongoexpress" → Abre o MongoDB UI
```

---

## ✅ Vantagens desta configuração:

- Dashboard centralizado
- Todos os links em um lugar
- React continua independente
- Fácil acesso aos serviços
- Não precisa lembrar das portas

---

**Pronto!** Agora você tem o link do React no Aspire Dashboard! 🚀

Execute o AppHost e veja o link `react-frontend` aparecer no dashboard.
