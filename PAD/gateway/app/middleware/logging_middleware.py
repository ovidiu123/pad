def logging_middleware(request, call_next):
    import logging
    from starlette.middleware.base import BaseHTTPMiddleware

    logging.basicConfig(level=logging.INFO)

    logger = logging.getLogger("LoggingMiddleware")
    
    logger.info(f"Request: {request.method} {request.url}")
    
    response = call_next(request)
    
    logger.info(f"Response: {response.status_code}")
    
    return response

class LoggingMiddleware(BaseHTTPMiddleware):
    async def dispatch(self, request, call_next):
        return logging_middleware(request, call_next)