using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Internet_Programciligi.Hubs
{
    [Authorize(Roles = "Admin")]
    public class AdminHub : Hub
    {
    }
}
