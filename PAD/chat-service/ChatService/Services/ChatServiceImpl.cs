using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ChatService.Data;
using ChatService.Models;

namespace ChatService.Services
{
    public class ChatServiceImpl : IChatService
    {
        private readonly ChatDbContext _db;

        public ChatServiceImpl(ChatDbContext db)
        {
            _db = db;
        }

        public async Task<ChatRoom> CreateRoom(string name)
        {
            var room = new ChatRoom
            {
                Id = Guid.NewGuid(),
                Name = name?.Trim() ?? "Room"
            };
            _db.Rooms.Add(room);
            await _db.SaveChangesAsync();
            return room;
        }

        public async Task<List<ChatRoom>> ListRooms()
        {
            return await _db.Rooms
                .OrderByDescending(r => r.CreatedAtUtc)
                .ToListAsync();
        }

        public async Task<ChatRoom> GetRoom(Guid roomId, int lastMessages = 50)
        {
            var room = await _db.Rooms.FirstOrDefaultAsync(r => r.Id == roomId);
            if (room == null) return null;

            // Load last N messages
            room.Messages = await _db.Messages
                .Where(m => m.RoomId == roomId)
                .OrderByDescending(m => m.CreatedAtUtc)
                .Take(lastMessages)
                .OrderBy(m => m.CreatedAtUtc)
                .ToListAsync();

            return room;
        }

        public async Task<ChatMessage> SendMessage(Guid roomId, string sender, string text)
        {
            var msg = new ChatMessage
            {
                Id = Guid.NewGuid(),
                RoomId = roomId,
                Sender = sender?.Trim() ?? "unknown",
                Text = text?.Trim() ?? "",
                IsPrivate = false,
                MessageType = "text"
            };
            _db.Messages.Add(msg);
            await _db.SaveChangesAsync();
            return msg;
        }

        public async Task<ChatMessage> SendPrivateMessage(Guid roomId, string sender, string recipient, string text)
        {
            var msg = new ChatMessage
            {
                Id = Guid.NewGuid(),
                RoomId = roomId,
                Sender = sender?.Trim() ?? "unknown",
                Recipient = recipient?.Trim(),
                Text = text?.Trim() ?? "",
                IsPrivate = true,
                MessageType = "text"
            };
            _db.Messages.Add(msg);
            await _db.SaveChangesAsync();
            return msg;
        }

        public async Task<ChatMessage> CreateDiceRoll(Guid roomId, string sender, int sides, int count)
        {
            sides = Math.Max(2, Math.Min(100, sides));
            count = Math.Max(1, Math.Min(20, count));

            var rolls = new List<int>();
            for (int i = 0; i < count; i++)
                rolls.Add(Random.Shared.Next(1, sides + 1));

            var text = $"{sender} rolled {count}d{sides}: [" + string.Join(", ", rolls) + $"] (sum={rolls.Sum()})";

            var msg = new ChatMessage
            {
                Id = Guid.NewGuid(),
                RoomId = roomId,
                Sender = sender?.Trim() ?? "unknown",
                Text = text,
                IsPrivate = false,
                MessageType = "roll"
            };
            _db.Messages.Add(msg);
            await _db.SaveChangesAsync();
            return msg;
        }

        public async Task<ChatMessage> GetMessage(Guid messageId)
        {
            return await _db.Messages.FirstOrDefaultAsync(m => m.Id == messageId);
        }

        public async Task<bool> DeleteMessage(Guid messageId)
        {
            var msg = await _db.Messages.FirstOrDefaultAsync(m => m.Id == messageId);
            if (msg == null) return false;
            _db.Messages.Remove(msg);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
