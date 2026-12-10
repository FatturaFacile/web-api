// <copyright file="UnfreezeInventoryCountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Releases the stock freeze of an open count (owner or admin): an administrative override whose reason is mandatory and kept in the
/// audit trail of the count.
/// </summary>
/// <param name="Id">The session.</param>
public sealed record UnfreezeInventoryCountCommand(Guid Id) : ICommand<InventoryCountSessionDto>, ITransactionalRequest, ICountDecisionRequest
{
    /// <inheritdoc/>
    public Optional<string?> Reason { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Notes { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> AssignedTo { get; init; }
}
