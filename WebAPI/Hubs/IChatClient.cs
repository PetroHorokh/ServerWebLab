using BLL.Models.ViewModels;

namespace WebAPI.Hubs;

/// <summary>The events <see cref="ChatHub"/> sends to connected clients.</summary>
public interface IChatClient
{
    /// <summary>A message was posted to a chat the client sees.</summary>
    /// <param name="message">The new message.</param>
    Task MessagePosted(ChatMessageViewModel message);

    /// <summary>A message was deleted.</summary>
    /// <param name="movieId">The movie the message belonged to.</param>
    /// <param name="messageId">The deleted message's ID.</param>
    Task MessageDeleted(Guid movieId, Guid messageId);
}
