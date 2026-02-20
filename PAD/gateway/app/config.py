import os

class Settings:
    REDIS_URL: str = os.getenv("REDIS_URL", "redis://localhost:6379")
    CHAT_SERVICE_URLS: list = os.getenv("CHAT_SERVICE_URLS", "http://localhost:5001").split(",")
    ASSET_SERVICE_URLS: list = os.getenv("ASSET_SERVICE_URLS", "http://localhost:5002").split(",")
    ALLOWED_ORIGINS: list = os.getenv("GATEWAY_ALLOWED_ORIGINS", "http://localhost:3000").split(",")

settings = Settings()