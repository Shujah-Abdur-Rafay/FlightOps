using Microsoft.AspNetCore.SignalR;

namespace FlightOps.Hubs
{
    public class FlightOpsHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
        }
    }
}
