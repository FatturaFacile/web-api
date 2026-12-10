// <copyright file="RejectInventoryCountLevelCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Rejects one level of the differences of a count; the reason is mandatory. Nothing is posted and the count goes back in progress.
/// </summary>
/// <param name="Id">The session.</param>
/// <param name="Level">The level (1 or 2).</param>
public sealed record RejectInventoryCountLevelCommand(Guid Id, int Level) : ICommand<InventoryCountSessionDto>, ITransactionalRequest, ICountDecisionRequest
{
    /// <inheritdoc/>
    public Optional<string?> Reason { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Notes { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> AssignedTo { get; init; }
}
