namespace WebAPI.Models;

/// <summary>The signed-in user, as described by their authentication cookie.</summary>
public sealed class CurrentUserResponse
{
    /// <summary>The user's ID.</summary>
    public required Guid Id { get; init; }

    /// <summary>The email the user signs in with.</summary>
    public required string Email { get; init; }

    /// <summary>The name shown next to the user's chat messages.</summary>
    public required string DisplayName { get; init; }

    /// <summary>The user's roles: <c>Admin</c> or <c>Member</c>.</summary>
    public required IReadOnlyList<string> Roles { get; init; }
}
