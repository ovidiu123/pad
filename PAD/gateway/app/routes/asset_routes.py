import json
import httpx
from fastapi import APIRouter, HTTPException, UploadFile, File, Form
from pydantic import BaseModel
from typing import Optional, Dict, Any

from app.config import settings
from app.services.load_balancer import RoundRobinLoadBalancer
from app.services.cache_service import CacheService

router = APIRouter()

lb = RoundRobinLoadBalancer(settings.ASSET_SERVICE_URLS)
cache = CacheService(redis_url=settings.REDIS_URL)


class UpdateMetaRequest(BaseModel):
    name: Optional[str] = None
    tags: Optional[str] = None


@router.get("/status")
async def asset_status():
    service_url = lb.get_next_service()
    async with httpx.AsyncClient() as client:
        try:
            r = await client.get(f"{service_url}/api/Assets/status", timeout=30.0)
            r.raise_for_status()
            return r.json()
        except httpx.HTTPError as e:
            raise HTTPException(status_code=503, detail=f"Asset service error: {str(e)}")


@router.post("/upload")
async def upload_asset(
    file: UploadFile = File(...),
    uploader: str = Form(...),
    tags: Optional[str] = Form(None),
):
    service_url = lb.get_next_service()
    async with httpx.AsyncClient() as client:
        try:
            files = {"file": (file.filename, await file.read(), file.content_type)}
            data = {"uploader": uploader, "tags": tags or ""}
            r = await client.post(f"{service_url}/api/Assets/upload", data=data, files=files, timeout=60.0)
            r.raise_for_status()
            return r.json()
        except httpx.HTTPError as e:
            raise HTTPException(status_code=503, detail=f"Asset service error: {str(e)}")


@router.get("")
async def list_assets():
    service_url = lb.get_next_service()
    async with httpx.AsyncClient() as client:
        try:
            r = await client.get(f"{service_url}/api/Assets", timeout=30.0)
            r.raise_for_status()
            return r.json()
        except httpx.HTTPError as e:
            raise HTTPException(status_code=503, detail=f"Asset service error: {str(e)}")


@router.get("/{asset_id}")
async def get_asset(asset_id: str):
    cache_key = f"asset:{asset_id}"
    cached = cache.get_cache(cache_key)
    if cached:
        try:
            return json.loads(cached)
        except Exception:
            pass

    service_url = lb.get_next_service()
    async with httpx.AsyncClient() as client:
        try:
            r = await client.get(f"{service_url}/api/Assets/{asset_id}", timeout=30.0)
            r.raise_for_status()
            data = r.json()
            cache.set_cache(cache_key, json.dumps(data), expiration=60)
            return data
        except httpx.HTTPError as e:
            raise HTTPException(status_code=503, detail=f"Asset service error: {str(e)}")


@router.get("/{asset_id}/download")
async def download_asset(asset_id: str):
    service_url = lb.get_next_service()
    async with httpx.AsyncClient() as client:
        try:
            r = await client.get(f"{service_url}/api/Assets/{asset_id}/download", timeout=60.0)
            r.raise_for_status()
            from fastapi.responses import Response
            return Response(
                content=r.content,
                media_type=r.headers.get("content-type", "application/octet-stream"),
                headers={"Content-Disposition": r.headers.get("content-disposition", "")},
            )
        except httpx.HTTPError as e:
            raise HTTPException(status_code=503, detail=f"Asset service error: {str(e)}")


@router.patch("/{asset_id}/meta")
async def update_asset_meta(asset_id: str, req: UpdateMetaRequest):
    service_url = lb.get_next_service()
    async with httpx.AsyncClient() as client:
        try:
            r = await client.patch(f"{service_url}/api/Assets/{asset_id}/meta", json=req.dict(), timeout=30.0)
            r.raise_for_status()
            cache.set_cache(f"asset:{asset_id}", "", expiration=1)
            return r.json()
        except httpx.HTTPError as e:
            raise HTTPException(status_code=503, detail=f"Asset service error: {str(e)}")


@router.delete("/{asset_id}")
async def delete_asset(asset_id: str):
    service_url = lb.get_next_service()
    async with httpx.AsyncClient() as client:
        try:
            r = await client.delete(f"{service_url}/api/Assets/{asset_id}", timeout=30.0)
            r.raise_for_status()
            cache.set_cache(f"asset:{asset_id}", "", expiration=1)
            return r.json()
        except httpx.HTTPError as e:
            raise HTTPException(status_code=503, detail=f"Asset service error: {str(e)}")
