// <copyright file="AssignInventoryCountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Assigns a count to a counter (owner or admin); an empty assignee clears the assignment.
/// </summary>
/// <param name="Id">The session.</param>
public sealed record AssignInventoryCountCommand(Guid Id) : ICommand<InventoryCountSessionDto>, ITransactionalRequest, ICountDecisionRequest
{
    /// <inheritdoc/>
    public Optional<string?> Reason { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Notes { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> AssignedTo { get; init; }
}
