// <copyright file="ICountDecisionRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// The body shared by the decisions on a count (the legacy "CountDecisionRequest"): approve, reject, assign, freeze and unfreeze.
/// </summary>
public interface ICountDecisionRequest
{
    /// <summary>
    /// Gets the reason (at most 1000 characters; mandatory to reject a level or release a freeze).
    /// </summary>
    public Optional<string?> Reason { get; }

    /// <summary>
    /// Gets the notes (at most 1000 characters).
    /// </summary>
    public Optional<string?> Notes { get; }

    /// <summary>
    /// Gets the user the count is assigned to.
    /// </summary>
    public Optional<Guid?> AssignedTo { get; }
}
