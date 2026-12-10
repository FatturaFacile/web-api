// <copyright file="FreezeInventoryCountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Freezes the stock of an open count (owner or admin): no movement may touch the counted area until the differences are approved or
/// the count is cancelled.
/// </summary>
/// <param name="Id">The session.</param>
public sealed record FreezeInventoryCountCommand(Guid Id) : ICommand<InventoryCountSessionDto>, ITransactionalRequest, ICountDecisionRequest
{
    /// <inheritdoc/>
    public Optional<string?> Reason { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Notes { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> AssignedTo { get; init; }
}
