using Microsoft.AspNetCore.SignalR;

namespace HotelManagementSystem.Api.Hubs
{
    public class HotelHub : Hub
    {
       
        public async Task SendNotification(string message)
        {
            await Clients.All.SendAsync("ReceiveNotification", message);
        }
    }
}
