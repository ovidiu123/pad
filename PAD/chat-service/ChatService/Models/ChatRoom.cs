using System;
using System.Collections.Generic;

namespace ChatService.Models
{
    public class ChatRoom
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public List<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
    }
}
