using BLL.Models.ViewModels;

namespace WebAPI.Hubs;

/// <summary>The result of <see cref="ChatHub.SendMessage"/>.</summary>
/// <param name="Message">The posted message, or null when it was rejected.</param>
/// <param name="Error">Why the message was rejected.</param>
/// <param name="ChatClosed">True when the caller can't post to this chat any more.</param>
public sealed record ChatSendResponse(ChatMessageViewModel? Message, string? Error, bool ChatClosed);
