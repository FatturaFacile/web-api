// <copyright file="RejectInventoryAdjustmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Adjustments;

/// <summary>
/// Rejects a stock adjustment that waits for approval; nothing is posted. Only a manager may reject it. The reason, notes and
/// delegate of the request are validated but have no effect, as in the legacy backend.
/// </summary>
/// <param name="Id">The adjustment.</param>
public sealed record RejectInventoryAdjustmentCommand(Guid Id) : ICommand<InventoryAdjustmentDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the reason (at most 1000 characters).
    /// </summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>
    /// Gets the notes (at most 2000 characters).
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Gets the user the decision is delegated to.
    /// </summary>
    public Optional<Guid?> DelegateToUserId { get; init; }
}
