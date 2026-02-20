using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ChatService.Models;

namespace ChatService.Services
{
    public interface IChatService
    {
        Task<ChatRoom> CreateRoom(string name);
        Task<List<ChatRoom>> ListRooms();

        Task<ChatRoom> GetRoom(Guid roomId, int lastMessages = 50);

        Task<ChatMessage> SendMessage(Guid roomId, string sender, string text);
        Task<ChatMessage> SendPrivateMessage(Guid roomId, string sender, string recipient, string text);

        Task<ChatMessage> CreateDiceRoll(Guid roomId, string sender, int sides, int count);

        Task<ChatMessage> GetMessage(Guid messageId);
        Task<bool> DeleteMessage(Guid messageId);
    }
}
