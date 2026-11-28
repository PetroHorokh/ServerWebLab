using Microsoft.AspNetCore.SignalR;

namespace WebAPI.Hubs;

/// <summary>Copies the hub caller's principal into <see cref="HubCallerUser"/> before every hub method runs.</summary>
public sealed class CurrentUserHubFilter : IHubFilter
{
    /// <inheritdoc />
    public ValueTask<object?> InvokeMethodAsync(
        HubInvocationContext invocationContext,
        Func<HubInvocationContext, ValueTask<object?>> next)
    {
        invocationContext.ServiceProvider.GetRequiredService<HubCallerUser>().Principal = invocationContext.Context.User;
        return next(invocationContext);
    }
}
