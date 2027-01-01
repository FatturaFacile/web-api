// <copyright file="ClassificationReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The classification reader.</summary>
/// <param name="classifications">The classifications.</param>
public sealed class ClassificationReader(IRepository<AbcXyzClassification> classifications)
{
    /// <summary>Runs the latest async operation.</summary>
    /// <param name="warehouseId">The warehouse id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IReadOnlyList<AbcXyzClassification>> LatestAsync(Guid? warehouseId, CancellationToken cancellationToken)
    {
        var rows = await classifications.ListAsync(c => c.WarehouseId == warehouseId, cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0)
        {
            return rows;
        }

        var period = rows.Max(c => (c.PeriodYear * 100) + c.PeriodMonth);
        return [.. rows.Where(c => (c.PeriodYear * 100) + c.PeriodMonth == period)];
    }
}
