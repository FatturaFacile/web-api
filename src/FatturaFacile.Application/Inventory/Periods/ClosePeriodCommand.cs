// <copyright file="ClosePeriodCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// Closes an inventory period for one warehouse, or for every active warehouse when none is named.
/// </summary>
public sealed record ClosePeriodCommand : ICommand<IReadOnlyList<InventoryPeriodClosingDto>>, ITransactionalRequest
{
    /// <summary>
    /// Gets the period ("YYYY-MM").
    /// </summary>
    public Optional<string?> Period { get; init; }

    /// <summary>
    /// Gets the warehouse to close; every active warehouse when empty.
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }
}
