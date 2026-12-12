// <copyright file="PickingWaveRuleReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Presents picking wave rules with the summary of their warehouse.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
public sealed class PickingWaveRuleReader(IRepository<Warehouse> warehouses)
{
    /// <summary>Presents the rules.</summary>
    /// <param name="rules">The rules.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules, in the same order.</returns>
    public Task<IReadOnlyList<PickingWaveRuleDto>> PresentAsync(IReadOnlyList<PickingWaveRule> rules, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rules);
        return PresentCoreAsync(rules, cancellationToken);
    }

    private async Task<IReadOnlyList<PickingWaveRuleDto>> PresentCoreAsync(IReadOnlyList<PickingWaveRule> rules, CancellationToken cancellationToken)
    {
        var ids = rules.Select(r => r.WarehouseId).Distinct().ToList();
        var rows = ids.Count == 0
            ? []
            : await warehouses.ListAsync(w => ids.Contains(w.Id), cancellationToken).ConfigureAwait(false);
        var byId = rows.ToDictionary(w => w.Id, w => new WmsRefDto(w.Id, w.Code, w.Name));
        return rules.Select(r => new PickingWaveRuleDto(
            r.Id,
            r.WarehouseId,
            r.Name,
            r.Code,
            r.IsActive,
            r.Priority,
            r.CarrierIds,
            r.CutoffTime?.ToString("HH:mm", CultureInfo.InvariantCulture),
            r.DeliveryPriority,
            r.ShippingZone,
            r.CountryCodes,
            r.PostalCodePrefixes,
            r.SingleLineOnly,
            r.MaxOrdersPerWave,
            r.MaxLinesPerWave,
            r.MaxTotalWeightKg,
            r.DefaultPickingStrategy,
            r.AutoRelease,
            r.Notes,
            byId.GetValueOrDefault(r.WarehouseId),
            r.CreatedAt,
            r.UpdatedAt)).ToList();
    }
}
