using Microsoft.AspNetCore.SignalR;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Service;

namespace SafeDrive.Api.Hubs;

public class LiveMonitoringService(IHubContext<MonitoringHub> hubContext) : ILiveMonitoringService
{
    public async Task BroadcastEventAsync(LiveEventDto liveEvent)
    {
        await hubContext.Clients
            .Group(MonitoringHub.SafetyManagersGroupName)
            .SendAsync("ReceiveEvent", liveEvent);
    }
}