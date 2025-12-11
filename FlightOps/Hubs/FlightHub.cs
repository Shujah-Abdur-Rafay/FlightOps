using Microsoft.AspNetCore.SignalR;

namespace FlightOps.Hubs
{
    public class FlightHub : Hub
    {
        // Optional: groups per flight if you want detail pages to only receive one flight
        public Task JoinFlightGroup(string flightId) => Groups.AddToGroupAsync(Context.ConnectionId, $"flight-{flightId}");
        public Task LeaveFlightGroup(string flightId) => Groups.RemoveFromGroupAsync(Context.ConnectionId, $"flight-{flightId}");
    }
}
