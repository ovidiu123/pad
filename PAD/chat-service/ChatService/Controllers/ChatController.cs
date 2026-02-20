using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ChatService.Services;

namespace ChatService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chat;

        public ChatController(IChatService chat)
        {
            _chat = chat;
        }

        [HttpGet("status")]
        public IActionResult Status()
        {
            return Ok(new
            {
                serviceName = "Chat Service",
                status = "Running",
                timestamp = DateTime.UtcNow
            });
        }

        public class CreateRoomRequest
        {
            public string Name { get; set; }
        }

        [HttpPost("room")]
        public async Task<IActionResult> CreateRoom([FromBody] CreateRoomRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Name))
                return BadRequest(new { message = "Room name is required." });

            var room = await _chat.CreateRoom(req.Name);
            return Ok(room);
        }

        [HttpGet("rooms")]
        public async Task<IActionResult> ListRooms()
        {
            var rooms = await _chat.ListRooms();
            return Ok(rooms);
        }

        [HttpGet("room/{id}")]
        public async Task<IActionResult> GetRoom(Guid id, [FromQuery] int last = 50)
        {
            var room = await _chat.GetRoom(id, last);
            if (room == null)
                return NotFound(new { message = "Room not found." });
            return Ok(room);
        }

        public class SendMessageRequest
        {
            public Guid RoomId { get; set; }
            public string Sender { get; set; }
            public string Text { get; set; }
        }

        [HttpPost("send")]
        public async Task<IActionResult> Send([FromBody] SendMessageRequest req)
        {
            if (req.RoomId == Guid.Empty) return BadRequest(new { message = "RoomId is required." });
            if (string.IsNullOrWhiteSpace(req.Sender)) return BadRequest(new { message = "Sender is required." });
            if (string.IsNullOrWhiteSpace(req.Text)) return BadRequest(new { message = "Text is required." });

            var msg = await _chat.SendMessage(req.RoomId, req.Sender, req.Text);
            return Ok(msg);
        }

        public class PrivateMessageRequest
        {
            public Guid RoomId { get; set; }
            public string Sender { get; set; }
            public string Recipient { get; set; }
            public string Text { get; set; }
        }

        [HttpPost("private")]
        public async Task<IActionResult> Private([FromBody] PrivateMessageRequest req)
        {
            if (req.RoomId == Guid.Empty) return BadRequest(new { message = "RoomId is required." });
            if (string.IsNullOrWhiteSpace(req.Sender)) return BadRequest(new { message = "Sender is required." });
            if (string.IsNullOrWhiteSpace(req.Recipient)) return BadRequest(new { message = "Recipient is required." });
            if (string.IsNullOrWhiteSpace(req.Text)) return BadRequest(new { message = "Text is required." });

            var msg = await _chat.SendPrivateMessage(req.RoomId, req.Sender, req.Recipient, req.Text);
            return Ok(msg);
        }

        public class DiceRollRequest
        {
            public Guid RoomId { get; set; }
            public string Sender { get; set; }
            public int Sides { get; set; } = 20;
            public int Count { get; set; } = 1;
        }

        [HttpPost("roll")]
        public async Task<IActionResult> Roll([FromBody] DiceRollRequest req)
        {
            if (req.RoomId == Guid.Empty) return BadRequest(new { message = "RoomId is required." });
            if (string.IsNullOrWhiteSpace(req.Sender)) return BadRequest(new { message = "Sender is required." });

            var msg = await _chat.CreateDiceRoll(req.RoomId, req.Sender, req.Sides, req.Count);
            return Ok(msg);
        }

        [HttpGet("message/{id}")]
        public async Task<IActionResult> GetMessage(Guid id)
        {
            var msg = await _chat.GetMessage(id);
            if (msg == null) return NotFound(new { message = "Message not found." });
            return Ok(msg);
        }

        [HttpDelete("message/{id}")]
        public async Task<IActionResult> DeleteMessage(Guid id)
        {
            var ok = await _chat.DeleteMessage(id);
            return Ok(new { deleted = ok });
        }
    }
}
