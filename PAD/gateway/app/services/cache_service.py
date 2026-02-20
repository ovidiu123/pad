from redis import Redis
from typing import Optional

class CacheService:
    def __init__(self, redis_url: str = 'redis://redis:6379'):
        try:
            self.redis_client = Redis.from_url(redis_url, decode_responses=True)
            self.redis_client.ping()
        except Exception as e:
            print(f"Redis connection failed: {e}")
            self.redis_client = None

    def set_cache(self, key: str, value: str, expiration: Optional[int] = None) -> bool:
        if not self.redis_client:
            return False
        try:
            if expiration:
                self.redis_client.setex(key, expiration, value)
            else:
                self.redis_client.set(key, value)
            return True
        except Exception:
            return False

    def get_cache(self, key: str) -> Optional[str]:
        if not self.redis_client:
            return None
        try:
            return self.redis_client.get(key)
        except Exception:
            return None

    def delete_cache(self, key: str) -> bool:
        if not self.redis_client:
            return False
        try:
            self.redis_client.delete(key)
            return True
        except Exception:
            return False

    def clear_cache(self):
        self.redis_client.flushall()