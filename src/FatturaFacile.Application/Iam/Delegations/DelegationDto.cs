// <copyright file="DelegationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Delegations;

/// <summary>
/// An access delegation as the API shows it.
/// </summary>
public sealed record DelegationDto
{
    /// <summary>
    /// Gets the identifier.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the user whose permissions are lent.
    /// </summary>
    public Party? Delegator { get; init; }

    /// <summary>
    /// Gets the user that receives them.
    /// </summary>
    public Party? Delegate { get; init; }

    /// <summary>
    /// Gets the role of the delegator at creation time.
    /// </summary>
    public string Role { get; init; } = string.Empty;

    /// <summary>
    /// Gets the modules the delegation is limited to; empty means every module.
    /// </summary>
    public IReadOnlyList<string> Modules { get; init; } = [];

    /// <summary>
    /// Gets the reason.
    /// </summary>
    public string? Reason { get; init; }

    /// <summary>
    /// Gets the start of the period.
    /// </summary>
    public DateTime StartsAt { get; init; }

    /// <summary>
    /// Gets the end of the period.
    /// </summary>
    public DateTime EndsAt { get; init; }

    /// <summary>
    /// Gets the instant the delegation was revoked.
    /// </summary>
    public DateTime? RevokedAt { get; init; }

    /// <summary>
    /// Gets the status: "active", "scheduled", "expired" or "revoked".
    /// </summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>
    /// A user taking part in a delegation.
    /// </summary>
    /// <param name="Id">The user identifier.</param>
    /// <param name="Name">The display name.</param>
    /// <param name="Email">The e-mail address.</param>
    public sealed record Party(Guid Id, string Name, string Email);
}
