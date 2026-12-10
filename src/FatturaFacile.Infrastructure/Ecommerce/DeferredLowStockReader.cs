// <copyright file="DeferredLowStockReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Dashboard.Widgets;

namespace FatturaFacile.Infrastructure.Ecommerce;

/// <summary>
/// Placeholder reader used until the products and inventory module is migrated: nothing is monitored.
/// </summary>
public sealed class DeferredLowStockReader : ILowStockReader
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<LowStockRow>> ListMonitoredAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<LowStockRow>>([]);
}
