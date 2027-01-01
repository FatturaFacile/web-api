// <copyright file="TenantInvitationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Settings.Invitations;

/// <summary>
/// An invitation as the access screen lists it (Laravel "InvitationResource").
/// </summary>
public sealed record TenantInvitationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the invited address.</summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>Gets the role given on acceptance.</summary>
    public string Role { get; init; } = string.Empty;

    /// <summary>Gets the custom role, which invitations do not carry yet.</summary>
    public Guid? CustomRoleId { get; init; }

    /// <summary>Gets the module levels given on acceptance.</summary>
    public IReadOnlyDictionary<string, string> Modules { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the teams, which invitations do not carry yet.</summary>
    public IReadOnlyList<Guid> TeamIds { get; init; } = [];

    /// <summary>Gets "pending", "accepted", "revoked" or "expired".</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the name of who invited.</summary>
    public string? InvitedBy { get; init; }

    /// <summary>Gets the expiry.</summary>
    public DateTime? ExpiresAt { get; init; }

    /// <summary>Gets the acceptance instant.</summary>
    public DateTime? AcceptedAt { get; init; }

    /// <summary>Gets when the link was last sent.</summary>
    public DateTime? LastSentAt { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }
}
