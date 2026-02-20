# Topic 4 MVP — Chat Service + Asset Management Service (FAF.PAD 21.1)

This repository implements **Topic 4** from the Extra Laboratory Task:

- **Gateway** (Python / FastAPI) — round-robin load balancing + Redis cache + Prometheus metrics
- **Chat Service** (C# / ASP.NET Core) — text chat, private messages, dice-roll actions, rooms
- **Asset Management Service** (C# / ASP.NET Core) — upload & manage images/tokens/maps/audio (files + metadata)

## Architecture (matches the requirement diagram)

User -> Gateway (round-robin + Redis cache) -> 2 services (3 replicas each)  
Each service has its **own database**.  
Monitoring: **Prometheus + Grafana** (metrics from gateway + both services).

## Quick start

```bash
docker compose up --build
```

### Gateway
- URL: http://localhost:8000
- Swagger: http://localhost:8000/docs
- Metrics: http://localhost:8000/metrics

### Prometheus / Grafana
- Prometheus: http://localhost:9090
- Grafana: http://localhost:3000 (default login: admin / admin)

## APIs (Gateway)

### Chat (proxied to Chat Service replicas)
- GET  `/chat/status`
- POST `/chat/room`              { name }
- GET  `/chat/rooms`
- GET  `/chat/room/{roomId}`
- POST `/chat/send`              { roomId, sender, text }
- POST `/chat/private`           { roomId, sender, recipient, text }
- POST `/chat/roll`              { roomId, sender, sides, count }
- GET  `/chat/message/{messageId}`
- DELETE `/chat/message/{messageId}`

### Assets (proxied to Asset Management replicas)
- GET  `/assets/status`
- POST `/assets/upload`          multipart/form-data (file, uploader, tags)
- GET  `/assets`
- GET  `/assets/{assetId}`
- GET  `/assets/{assetId}/download`
- PATCH `/assets/{assetId}/meta` { name?, tags? }
- DELETE `/assets/{assetId}`

## Notes
- No UI is required; test with Swagger or Postman.
- Redis is used for short-lived caching (room details and asset metadata).
- Each service exposes `/metrics` for Prometheus (ASP.NET `MapMetrics()`).
