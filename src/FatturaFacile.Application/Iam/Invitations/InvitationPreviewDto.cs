// <copyright file="InvitationPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Invitations;

/// <summary>
/// What an invitee sees before accepting a tenant invitation.
/// </summary>
public sealed record InvitationPreviewDto
{
    /// <summary>
    /// Gets the invited e-mail address.
    /// </summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Gets the role the invitee will get.
    /// </summary>
    public string Role { get; init; } = string.Empty;

    /// <summary>
    /// Gets the identifier of the inviting tenant.
    /// </summary>
    public Guid TenantId { get; init; }

    /// <summary>
    /// Gets the name of the inviting tenant.
    /// </summary>
    public string TenantName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the modules the invitation is limited to (empty when it is not limited).
    /// </summary>
    public IReadOnlyList<string> Modules { get; init; } = [];

    /// <summary>
    /// Gets the instant after which the invitation can no longer be accepted.
    /// </summary>
    public DateTime? ExpiresAt { get; init; }

    /// <summary>
    /// Gets a value indicating whether an account with the invited e-mail address already exists (the invitee must
    /// then be signed in to accept).
    /// </summary>
    public bool HasAccount { get; init; }
}
