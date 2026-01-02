using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace LocalBazar.Hubs
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(string receiverId, string message)
        {
            // Broadcast message (for demo – later you can filter per user)
            await Clients.All.SendAsync("ReceiveMessage", Context.User.Identity.Name, message);
        }
    }
}