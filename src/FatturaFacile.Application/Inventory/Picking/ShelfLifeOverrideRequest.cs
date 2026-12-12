// <copyright file="ShelfLifeOverrideRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// The "override" object of the body that confirms a pick: the exception a manager authorises to a shelf-life or FEFO rule.
/// </summary>
public sealed record ShelfLifeOverrideRequest
{
    /// <summary>
    /// Gets the reason code of the override.
    /// </summary>
    public Optional<string?> ReasonCode { get; init; }

    /// <summary>
    /// Gets the justification (5 to 2000 characters).
    /// </summary>
    public Optional<string?> JustificationNotes { get; init; }

    /// <summary>
    /// Gets the supervisor that stands behind the override, when it is not the person who picks.
    /// </summary>
    public Optional<Guid?> AuthorizerId { get; init; }

    /// <summary>
    /// Gets the password of the supervisor; it is required with the supervisor.
    /// </summary>
    public Optional<string?> AuthorizerPassword { get; init; }
}
