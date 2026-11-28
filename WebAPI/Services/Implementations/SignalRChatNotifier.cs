using BLL.Models.ViewModels;
using BLL.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;
using WebAPI.Hubs;

namespace WebAPI.Services.Implementations;

/// <summary>Broadcasts chat changes through <see cref="ChatHub"/>: public messages to the movie's group, private ones to their audience.</summary>
public sealed class SignalRChatNotifier(IHubContext<ChatHub, IChatClient> hubContext) : IChatNotifier
{
    /// <inheritdoc />
    public Task MessagePostedAsync(ChatMessageViewModel message, IReadOnlyCollection<Guid> privateAudience, CancellationToken cancellationToken = default) =>
        message.IsPrivate
            ? hubContext.Clients.Users(ToUserIds(privateAudience)).MessagePosted(message)
            : hubContext.Clients.Group(ChatHub.MovieGroup(message.MovieId)).MessagePosted(message);

    /// <inheritdoc />
    public async Task MessageDeletedAsync(Guid movieId, Guid messageId, IReadOnlyCollection<Guid> privateAudience, CancellationToken cancellationToken = default)
    {
        await hubContext.Clients.Group(ChatHub.MovieGroup(movieId)).MessageDeleted(movieId, messageId);

        if (privateAudience.Count > 0)
        {
            await hubContext.Clients.Users(ToUserIds(privateAudience)).MessageDeleted(movieId, messageId);
        }
    }

    private static List<string> ToUserIds(IEnumerable<Guid> userIds) =>
        userIds.Select(id => id.ToString()).ToList();
}
