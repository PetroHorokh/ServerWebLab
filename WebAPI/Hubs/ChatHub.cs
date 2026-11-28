using BLL.Common;
using BLL.Models.Actions;
using BLL.Models.ViewModels;
using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace WebAPI.Hubs;

/// <summary>
/// Live movie chat at <see cref="Path"/>. Every movie is a SignalR group; guests can join and read,
/// signed-in admins and members can also send.
/// </summary>
public sealed class ChatHub(IChatService chatService) : Hub<IChatClient>
{
    /// <summary>The URL path the hub is mapped to.</summary>
    public const string Path = "/hubs/chat";

    private const string ChatClosedMessage = "This movie no longer exists, so its chat is closed.";

    /// <summary>Returns the SignalR group name of a movie's chat.</summary>
    /// <param name="movieId">The movie's ID.</param>
    public static string MovieGroup(Guid movieId) => $"movie:{movieId}";

    /// <summary>
    /// Joins the movie's chat and returns the messages after <paramref name="afterId"/> and the IDs deleted
    /// since <paramref name="since"/>, or null when the movie doesn't exist.
    /// </summary>
    /// <param name="movieId">The movie's ID.</param>
    /// <param name="afterId">The last message the caller already has; null returns the latest messages.</param>
    /// <param name="since">The <c>SyncedAt</c> value of the caller's previous sync, in UTC.</param>
    public async Task<ChatUpdatesViewModel?> JoinMovie(Guid movieId, Guid? afterId, DateTime? since)
    {
        if (!await chatService.MovieExistsAsync(movieId, Context.ConnectionAborted))
        {
            return null;
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, MovieGroup(movieId), Context.ConnectionAborted);
        return await chatService.GetUpdatesAsync(movieId, afterId, since, Context.ConnectionAborted);
    }

    /// <summary>Stops receiving the movie's chat messages.</summary>
    /// <param name="movieId">The movie's ID.</param>
    public Task LeaveMovie(Guid movieId) =>
        Groups.RemoveFromGroupAsync(Context.ConnectionId, MovieGroup(movieId), Context.ConnectionAborted);

    /// <summary>Posts a text message to the movie's chat.</summary>
    /// <param name="movieId">The movie's ID.</param>
    /// <param name="message">The message text.</param>
    /// <param name="isPrivate">True to make the message visible only to its sender and admins.</param>
    [Authorize(Roles = AppRoles.AdminOrMember)]
    public async Task<ChatSendResponse> SendMessage(Guid movieId, string? message, bool isPrivate)
    {
        var input = new ChatMessageCreateModel { Message = message, IsPrivate = isPrivate };
        var result = await chatService.SendAsync(movieId, input, [], Context.ConnectionAborted);

        return result.Status switch
        {
            ServiceResultStatus.Success => new ChatSendResponse(result.Value, null, false),
            ServiceResultStatus.NotFound => new ChatSendResponse(null, ChatClosedMessage, true),
            ServiceResultStatus.Forbidden => new ChatSendResponse(null, result.Error, true),
            _ => new ChatSendResponse(null, result.Error, false),
        };
    }
}
