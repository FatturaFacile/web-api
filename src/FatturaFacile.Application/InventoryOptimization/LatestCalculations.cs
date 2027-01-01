// <copyright file="LatestCalculations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The latest calculations.</summary>
/// <param name="calculations">The calculations.</param>
public sealed class LatestCalculations(IRepository<SafetyStockCalculation> calculations)
{
    /// <summary>Runs the latest operation.</summary>
    /// <param name="rows">The rows.</param>
    /// <returns>The result.</returns>
    public static IEnumerable<SafetyStockCalculation> Latest(IEnumerable<SafetyStockCalculation> rows) =>
        rows.GroupBy(c => (c.TenantId, c.WarehouseId))
            .SelectMany(g =>
            {
                var latest = g.Max(c => c.CalculationDate);
                return g.Where(c => c.CalculationDate == latest);
            });

    /// <summary>Runs the load async operation.</summary>
    /// <param name="warehouseId">The warehouse id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IReadOnlyList<SafetyStockCalculation>> LoadAsync(Guid? warehouseId, CancellationToken cancellationToken)
    {
        var rows = await calculations.ListAsync(c => warehouseId == null || c.WarehouseId == warehouseId, cancellationToken).ConfigureAwait(false);
        return [.. Latest(rows)];
    }
}
