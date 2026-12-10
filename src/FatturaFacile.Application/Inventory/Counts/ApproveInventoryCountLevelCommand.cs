// <copyright file="ApproveInventoryCountLevelCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Approves one level of the differences of a count: level 1 is the warehouse manager, level 2 the finance approver.
/// </summary>
/// <param name="Id">The session.</param>
/// <param name="Level">The level (1 or 2).</param>
public sealed record ApproveInventoryCountLevelCommand(Guid Id, int Level) : ICommand<InventoryCountSessionDto>, ITransactionalRequest, ICountDecisionRequest
{
    /// <inheritdoc/>
    public Optional<string?> Reason { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Notes { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> AssignedTo { get; init; }
}
