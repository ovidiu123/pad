from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware
from prometheus_fastapi_instrumentator import Instrumentator

from app.routes import chat_routes, asset_routes
from app.config import settings

app = FastAPI(title="Topic 4 Gateway — Chat + Asset Management")

app.add_middleware(
    CORSMiddleware,
    allow_origins=settings.ALLOWED_ORIGINS,
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

# Prometheus metrics at /metrics
Instrumentator().instrument(app).expose(app)

app.include_router(chat_routes.router, prefix="/chat", tags=["Chat Service"])
app.include_router(asset_routes.router, prefix="/assets", tags=["Asset Management"])

@app.get("/")
def root():
    return {"message": "Gateway running. Use /docs for Swagger UI."}

@app.get("/health")
def health():
    return {"status": "healthy"}
