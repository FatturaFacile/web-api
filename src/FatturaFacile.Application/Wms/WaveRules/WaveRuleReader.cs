// <copyright file="WaveRuleReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.WaveRules;

/// <summary>
/// Presents wave rules with the summary of their warehouse.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
public sealed class WaveRuleReader(IRepository<Warehouse> warehouses)
{
    /// <summary>Presents the rules.</summary>
    /// <param name="rules">The rules.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules, in the same order.</returns>
    public Task<IReadOnlyList<WaveRuleDto>> PresentAsync(IReadOnlyList<WaveRule> rules, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rules);
        return PresentCoreAsync(rules, cancellationToken);
    }

    private async Task<IReadOnlyList<WaveRuleDto>> PresentCoreAsync(IReadOnlyList<WaveRule> rules, CancellationToken cancellationToken)
    {
        var ids = rules.Select(r => r.WarehouseId).Distinct().ToList();
        var rows = ids.Count == 0
            ? []
            : await warehouses.ListAsync(w => ids.Contains(w.Id), cancellationToken).ConfigureAwait(false);
        var byId = rows.ToDictionary(w => w.Id, w => new WmsRefDto(w.Id, w.Code, w.Name));
        return rules.Select(r => new WaveRuleDto(
            r.Id,
            r.WarehouseId,
            r.Name,
            r.MinPriority,
            r.DueWithinHours,
            r.ReferencePrefix,
            r.MinTasks,
            r.MaxTasks,
            r.Priority,
            r.IsActive,
            r.Notes,
            byId.GetValueOrDefault(r.WarehouseId),
            r.CreatedAt,
            r.UpdatedAt)).ToList();
    }
}
