import json
import httpx
from fastapi import APIRouter, HTTPException, UploadFile, File, Form
from pydantic import BaseModel
from typing import Optional, List, Dict, Any

from app.config import settings
from app.services.load_balancer import RoundRobinLoadBalancer
from app.services.cache_service import CacheService

router = APIRouter()

lb = RoundRobinLoadBalancer(settings.CHAT_SERVICE_URLS)
cache = CacheService(redis_url=settings.REDIS_URL)


class CreateRoomRequest(BaseModel):
    name: str


class SendMessageRequest(BaseModel):
    roomId: str
    sender: str
    text: str


class PrivateMessageRequest(BaseModel):
    roomId: str
    sender: str
    recipient: str
    text: str


class DiceRollRequest(BaseModel):
    roomId: str
    sender: str
    sides: int = 20
    count: int = 1


@router.get("/status")
async def chat_status():
    service_url = lb.get_next_service()
    async with httpx.AsyncClient() as client:
        try:
            r = await client.get(f"{service_url}/api/Chat/status", timeout=30.0)
            r.raise_for_status()
            return r.json()
        except httpx.HTTPError as e:
            raise HTTPException(status_code=503, detail=f"Chat service error: {str(e)}")


@router.post("/room")
async def create_room(req: CreateRoomRequest):
    service_url = lb.get_next_service()
    async with httpx.AsyncClient() as client:
        try:
            r = await client.post(f"{service_url}/api/Chat/room", json=req.dict(), timeout=30.0)
            r.raise_for_status()
            return r.json()
        except httpx.HTTPError as e:
            raise HTTPException(status_code=503, detail=f"Chat service error: {str(e)}")


@router.get("/rooms")
async def list_rooms():
    service_url = lb.get_next_service()
    async with httpx.AsyncClient() as client:
        try:
            r = await client.get(f"{service_url}/api/Chat/rooms", timeout=30.0)
            r.raise_for_status()
            return r.json()
        except httpx.HTTPError as e:
            raise HTTPException(status_code=503, detail=f"Chat service error: {str(e)}")


@router.get("/room/{room_id}")
async def get_room(room_id: str):
    cache_key = f"chat:room:{room_id}"
    cached = cache.get_cache(cache_key)
    if cached:
        try:
            return json.loads(cached)
        except Exception:
            pass

    service_url = lb.get_next_service()
    async with httpx.AsyncClient() as client:
        try:
            r = await client.get(f"{service_url}/api/Chat/room/{room_id}", timeout=30.0)
            r.raise_for_status()
            data = r.json()
            cache.set_cache(cache_key, json.dumps(data), expiration=30)
            return data
        except httpx.HTTPError as e:
            raise HTTPException(status_code=503, detail=f"Chat service error: {str(e)}")


@router.post("/send")
async def send_message(req: SendMessageRequest):
    service_url = lb.get_next_service()
    async with httpx.AsyncClient() as client:
        try:
            r = await client.post(f"{service_url}/api/Chat/send", json=req.dict(), timeout=30.0)
            r.raise_for_status()
            # invalidate room cache
            cache.set_cache(f"chat:room:{req.roomId}", "", expiration=1)
            return r.json()
        except httpx.HTTPError as e:
            raise HTTPException(status_code=503, detail=f"Chat service error: {str(e)}")


@router.post("/private")
async def send_private_message(req: PrivateMessageRequest):
    service_url = lb.get_next_service()
    async with httpx.AsyncClient() as client:
        try:
            r = await client.post(f"{service_url}/api/Chat/private", json=req.dict(), timeout=30.0)
            r.raise_for_status()
            cache.set_cache(f"chat:room:{req.roomId}", "", expiration=1)
            return r.json()
        except httpx.HTTPError as e:
            raise HTTPException(status_code=503, detail=f"Chat service error: {str(e)}")


@router.post("/roll")
async def roll_dice(req: DiceRollRequest):
    service_url = lb.get_next_service()
    async with httpx.AsyncClient() as client:
        try:
            r = await client.post(f"{service_url}/api/Chat/roll", json=req.dict(), timeout=30.0)
            r.raise_for_status()
            cache.set_cache(f"chat:room:{req.roomId}", "", expiration=1)
            return r.json()
        except httpx.HTTPError as e:
            raise HTTPException(status_code=503, detail=f"Chat service error: {str(e)}")


@router.get("/message/{message_id}")
async def get_message(message_id: str):
    service_url = lb.get_next_service()
    async with httpx.AsyncClient() as client:
        try:
            r = await client.get(f"{service_url}/api/Chat/message/{message_id}", timeout=30.0)
            r.raise_for_status()
            return r.json()
        except httpx.HTTPError as e:
            raise HTTPException(status_code=503, detail=f"Chat service error: {str(e)}")


@router.delete("/message/{message_id}")
async def delete_message(message_id: str, roomId: Optional[str] = None):
    service_url = lb.get_next_service()
    async with httpx.AsyncClient() as client:
        try:
            r = await client.delete(f"{service_url}/api/Chat/message/{message_id}", timeout=30.0)
            r.raise_for_status()
            if roomId:
                cache.set_cache(f"chat:room:{roomId}", "", expiration=1)
            return r.json()
        except httpx.HTTPError as e:
            raise HTTPException(status_code=503, detail=f"Chat service error: {str(e)}")
