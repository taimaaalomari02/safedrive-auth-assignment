using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
namespace SafeDrive.Api.Hubs
{
    [Authorize(Roles = "Admin,SafetyManager")]
    public class MonitoringHub : Hub
    {
        public const string SafetyManagersGroupName = "safety-managers";
        // حط اسم مجموعة ثابت حتى ما يصير فيه أي غلط لما بدنا نتعامل معه من الناحية الإملائية
        public override async Task OnConnectedAsync()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, SafetyManagersGroupName);
            await base.OnConnectedAsync();
        }
    }
}
