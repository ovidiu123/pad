from typing import List
import threading

class RoundRobinLoadBalancer:
    def __init__(self, services: List[str]):
        self.services = services
        self.index = 0
        self.lock = threading.Lock()

    def get_next_service(self) -> str:
        with self.lock:
            service = self.services[self.index]
            self.index = (self.index + 1) % len(self.services)
            return service

    def update_services(self, services: List[str]):
        with self.lock:
            self.services = services
            self.index = 0


# Example usage
if __name__ == "__main__":
    services = ["http://chat-service", "http://asset-management-service"]
    load_balancer = RoundRobinLoadBalancer(services)

    # Simulate requests
    for _ in range(10):
        print(load_balancer.get_next_service())  # This will print the service URL in a round-robin manner.