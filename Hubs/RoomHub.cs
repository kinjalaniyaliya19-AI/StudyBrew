using Microsoft.AspNetCore.SignalR;
using StudyBrew.Data;
using StudyBrew.Models;
using System;
using System.Threading.Tasks;

namespace StudyBrew.Hubs
{
    public class RoomHub : Hub
    {
        private readonly ApplicationDbContext _db;

        public RoomHub(ApplicationDbContext db)
        {
            _db = db;
        }

        public override async Task OnConnectedAsync()
        {
            var http = Context.GetHttpContext();
            var roomIdStr = http?.Request.Query["roomId"].ToString();

            if (string.IsNullOrWhiteSpace(roomIdStr))
            {
                await base.OnConnectedAsync();
                return; // no group to join
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, roomIdStr);
            await Clients.Caller.SendAsync("ConnectedToRoom", roomIdStr);
            await base.OnConnectedAsync();
        }

        public async Task SendMessage(string roomId, string userId, string userName, string message)
        {
            if (string.IsNullOrWhiteSpace(roomId) || string.IsNullOrWhiteSpace(message))
                return;

            var msg = new ChatMessage
            {
                RoomId = int.TryParse(roomId, out var rid) ? rid : 0,
                UserId = userId,
                UserName = string.IsNullOrWhiteSpace(userName) ? "User" : userName,
                Message = message,
                SentAt = DateTime.UtcNow,
                IsBot = false
            };

            _db.ChatMessages.Add(msg);
            await _db.SaveChangesAsync();

            // Broadcast to everyone in this room
            await Clients.Group(roomId).SendAsync("ReceiveMessage", new
            {
                msg.UserName,
                msg.Message,
                SentAt = msg.SentAt.ToString("HH:mm")
            });
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var http = Context.GetHttpContext();
            var roomIdStr = http?.Request.Query["roomId"].ToString();
            if (!string.IsNullOrWhiteSpace(roomIdStr))
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomIdStr);
            }
            await base.OnDisconnectedAsync(exception);
        }
    }
}
