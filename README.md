# CyberTask

> Plataforma de gerenciamento de projetos estilo Jira/Trello com visual cyberpunk/neon.
> Projeto de portfólio — ASP.NET Core 10 + Vue 2 + SQL Server + SignalR.

## Stack

| Camada | Tecnologia |
|---|---|
| Backend | ASP.NET Core 10 Web API |
| Frontend | Vue 2, Vuex, Vue Router |
| Banco | SQL Server + EF Core 10 |
| Real-time | SignalR (WebSocket) |
| Drag & Drop | SortableJS |
| Charts | Chart.js |
| Auth | JWT + HttpOnly refresh token |

## Rodando localmente

```bash
# Backend
cd CyberTask.API
dotnet ef database update
dotnet run
# API em http://localhost:5000 | Swagger em http://localhost:5000/swagger

# Frontend
cd cybertask-ui
npm install
npm run serve
# UI em http://localhost:8080
```

Requisitos: .NET 10 SDK, SQL Server (ou Docker), Node 18+

## Roadmap

### Implementado
- [x] Realtime Kanban (SignalR drag & drop)
- [x] Presence system (avatares online, "está digitando")
- [x] Undo card move (toast 5s com token)
- [x] Ctrl+K global search
- [x] Activity feed + event timeline por card
- [x] 3 temas cyberpunk (Classic / Tokyo / Synthwave)
- [x] Sprint tracking + burndown chart
- [x] Mini analytics no dashboard
- [x] Keyboard shortcuts
- [x] Cyber sounds (opcional)
- [x] Skeleton loading

### Próximas versões
- [ ] Redis SignalR backplane (multi-instância)
- [ ] Docker Compose (API + UI + SQL Server)
- [ ] Multi-workspace
- [ ] PWA support
- [ ] Export sprint report (PDF)

## Architecture

See [docs/adr/](docs/adr/) for architecture decision records.
