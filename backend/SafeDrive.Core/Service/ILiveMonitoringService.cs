using SafeDrive.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Service
{
    public interface ILiveMonitoringService
    {
        Task BroadcastEventAsync(LiveEventDto liveEvent);
    }
}
