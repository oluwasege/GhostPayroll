using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace GhostPayroll.Api.Hubs;

[Authorize]
public class NotifyHub : Hub { }
