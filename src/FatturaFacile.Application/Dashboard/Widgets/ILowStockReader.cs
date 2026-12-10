// <copyright file="ILowStockReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Dashboard.Widgets;

/// <summary>
/// Reads the active, inventory-tracked products with a minimum stock together with their stock. The products and the
/// stock ledger are ported by the inventory slices; until then the default implementation reads nothing.
/// </summary>
public interface ILowStockReader
{
    /// <summary>Lists every monitored product and variant with its stock level.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The monitored rows, at or below their minimum or not.</returns>
    public Task<IReadOnlyList<LowStockRow>> ListMonitoredAsync(CancellationToken cancellationToken);
}
