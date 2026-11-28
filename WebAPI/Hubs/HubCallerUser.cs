using System.Security.Claims;

namespace WebAPI.Hubs;

/// <summary>The principal of the current hub invocation, or null outside SignalR calls.</summary>
public sealed class HubCallerUser
{
    /// <summary>The hub caller's principal.</summary>
    public ClaimsPrincipal? Principal { get; set; }
}
