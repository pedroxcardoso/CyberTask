# CyberTask

> Plataforma de gerenciamento de projetos estilo Jira/Trello com visual cyberpunk/neon.  
> Projeto de portfólio — ASP.NET Core 10 + Vue 2 + SQL Server + SignalR.

---

## Pré-requisitos

| Ferramenta | Versão mínima | Download |
|---|---|---|
| .NET SDK | 10.0 | https://dotnet.microsoft.com/download |
| SQL Server | 2019+ ou Express | https://www.microsoft.com/sql-server |
| Node.js | 18+ | https://nodejs.org |
| Git | qualquer | https://git-scm.com |

> **Alternativa ao SQL Server local:** use Docker  
> ```bash
> docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=CyberTask@123" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
> ```

---

## Instalação

### 1. Clonar o repositório

```bash
git clone https://github.com/pedroxcardoso/CyberTask.git
cd CyberTask
```

### 2. Configurar o backend

Abra `CyberTask.API/appsettings.json` e ajuste a connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CyberTask;User Id=sa;Password=SUA_SENHA;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "troque-por-uma-chave-secreta-de-pelo-menos-32-caracteres",
    "Issuer": "CyberTask",
    "Audience": "CyberTask",
    "AccessTokenMinutes": 15,
    "RefreshTokenDays": 7
  },
  "FileStorage": {
    "BasePath": "wwwroot/uploads",
    "MaxFileSizeBytes": 10485760
  },
  "AllowedOrigins": ["http://localhost:8080"]
}
```

> **Importante:** nunca comite a `Jwt.Key` real em repositórios públicos.  
> Use `dotnet user-secrets` ou variáveis de ambiente em produção.

### 3. Criar o banco de dados

```bash
cd CyberTask.API
dotnet ef database update
```

Isso aplica todas as migrations e cria as tabelas automaticamente.

### 4. Rodar o backend

```bash
dotnet run --project CyberTask.API
```

A API ficará disponível em:
- **API:** `http://localhost:5000`
- **Swagger UI:** `http://localhost:5000/swagger`

### 5. Rodar o frontend *(quando implementado)*

```bash
cd cybertask-ui
npm install
npm run serve
```

Frontend em `http://localhost:8080`

---

## Estrutura do projeto

```
CyberTask/
├── CyberTask.API/              # ASP.NET Core 10 Web API
│   ├── Controllers/            # 12 controllers (Auth, Boards, Cards, ...)
│   ├── CQRS/
│   │   ├── Commands/           # MoveCardCommand, CreateCardCommand, CreateSprintCommand
│   │   └── Queries/            # GetBoardQuery, GetBurndownQuery, GetAnalyticsQuery, SearchQuery
│   ├── Hubs/                   # SignalR BoardHub (presença, eventos real-time)
│   ├── Models/                 # 10 entidades EF Core
│   ├── Services/               # AuthService, FileService, PresenceService, UndoService
│   ├── Data/                   # AppDbContext + Migrations
│   └── appsettings.json
├── CyberTask.Tests/            # xUnit + FluentAssertions
│   ├── Services/               # AuthServiceTests, UndoServiceTests
│   ├── Commands/               # MoveCardCommandTests
│   └── Queries/                # GetBurndownQueryTests, GetAnalyticsQueryTests
├── docs/
│   ├── adr/                    # 7 Architecture Decision Records
│   └── superpowers/            # Planos e specs de desenvolvimento
└── README.md
```

---

## Rodando os testes

```bash
dotnet test CyberTask.sln
```

Saída esperada: **10 testes, 0 falhas.**

---

## Endpoints principais

| Método | Rota | Descrição |
|---|---|---|
| POST | `/api/auth/register` | Criar conta |
| POST | `/api/auth/login` | Login (retorna JWT + refresh cookie) |
| POST | `/api/auth/refresh` | Renovar access token |
| POST | `/api/auth/logout` | Invalidar refresh token |
| GET | `/api/boards` | Listar boards do usuário |
| POST | `/api/boards` | Criar board |
| POST | `/api/boards/{id}/members` | Convidar membro |
| GET | `/api/boards/{id}/columns` | Colunas do board |
| POST | `/api/cards` | Criar card |
| PATCH | `/api/cards/{id}/move` | Mover card (retorna undoToken) |
| POST | `/api/cards/{id}/undo-move` | Desfazer movimento (5s → 30s) |
| GET | `/api/sprints/{id}/burndown` | Dados do burndown chart |
| GET | `/api/analytics` | Dashboard analytics |
| GET | `/api/search?q=termo` | Busca global (mín. 2 chars) |
| WS | `/hubs/board` | SignalR — presença e eventos |

Documentação completa em `/swagger` com todos os payloads.

---

## Stack

| Camada | Tecnologia |
|---|---|
| Backend | ASP.NET Core 10 Web API |
| Frontend | Vue 2, Vuex, Vue Router |
| Banco | SQL Server + EF Core 10 |
| Real-time | SignalR (WebSocket/SSE/Long Polling) |
| Drag & Drop | SortableJS |
| Charts | Chart.js |
| Auth | JWT Bearer (15min) + HttpOnly cookie refresh (7 dias) |
| Hash | BCrypt |
| Testes | xUnit + FluentAssertions + EF InMemory |

---

## Troubleshooting

**`dotnet ef database update` falha com erro de conexão**  
Verifique se o SQL Server está rodando e se a connection string em `appsettings.json` está correta.

**Porta 5000 já em uso**  
```bash
dotnet run --project CyberTask.API --urls "http://localhost:5001"
```
E atualize `AllowedOrigins` no `appsettings.json` se necessário.

**`Trust Server Certificate` obrigatório**  
Adicione `TrustServerCertificate=True` na connection string se o SQL Server usar certificado auto-assinado.

**Testes falham com erro de banco**  
Os testes usam EF Core InMemory — não precisam de SQL Server. Se falhar, verifique a versão do .NET SDK: `dotnet --version` (deve ser 10.x).

---

## Roadmap

### Implementado
- [x] Realtime Kanban (SignalR drag & drop)
- [x] Presence system (avatares online, "está digitando")
- [x] Undo card move (toast 5s com token de 30s no servidor)
- [x] Ctrl+K global search
- [x] Activity feed + event timeline por card
- [x] Sprint tracking + burndown chart
- [x] Mini analytics no dashboard
- [x] File attachments nos cards
- [x] Notificações

### Próximas versões
- [ ] Redis SignalR backplane (multi-instância)
- [ ] Docker Compose (API + UI + SQL Server)
- [ ] Multi-workspace
- [ ] PWA support
- [ ] Export sprint report (PDF)

---

## Architecture Decision Records

Decisões técnicas documentadas em [`docs/adr/`](docs/adr/):

| ADR | Decisão |
|---|---|
| [001](docs/adr/001-use-signalr.md) | SignalR para comunicação real-time |
| [002](docs/adr/002-why-vue2.md) | Vue 2 como framework frontend |
| [003](docs/adr/003-optimistic-updates.md) | Optimistic updates no drag & drop |
| [004](docs/adr/004-soft-delete.md) | Soft delete com EF global query filters |
| [005](docs/adr/005-cqrs-without-mediatr.md) | CQRS sem MediatR |
| [006](docs/adr/006-local-file-storage.md) | Armazenamento local de arquivos |
| [007](docs/adr/007-in-memory-presence.md) | Presença em memória com ConcurrentDictionary |
