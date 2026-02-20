using System;

namespace ChatService.Models
{
    public class ChatMessage
    {
        public Guid Id { get; set; }
        public Guid RoomId { get; set; }

        public string Sender { get; set; }
        public string Recipient { get; set; } // optional for private messages
        public string Text { get; set; }

        public bool IsPrivate { get; set; }
        public string MessageType { get; set; } = "text"; // text | roll | system
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public ChatRoom Room { get; set; }
    }
}
