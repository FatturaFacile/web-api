// <copyright file="ReopenInventoryPeriodCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// Reopens a closed inventory period.
/// </summary>
/// <param name="Id">The closing to reopen.</param>
public sealed record ReopenInventoryPeriodCommand(Guid Id) : ICommand<InventoryPeriodClosingDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the reason of the reopening.
    /// </summary>
    public Optional<string?> Reason { get; init; }
}
