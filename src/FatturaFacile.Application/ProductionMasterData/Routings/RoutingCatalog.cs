// <copyright file="RoutingCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Structure;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Finds the routing that applies to an item.</summary>
/// <param name="routings">The routings.</param>
/// <param name="reader">The routing reader.</param>
/// <param name="centers">The work centers.</param>
public sealed class RoutingCatalog(
    IRepository<ManufacturingRouting> routings,
    RoutingReader reader,
    IRepository<ManufacturingWorkCenter> centers)
{
    /// <summary>Gets the effective routing as the cost rollup reads it.</summary>
    /// <param name="itemId">The item.</param>
    /// <param name="date">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The routing, or null.</returns>
    public async Task<CostingRouting?> FindCostingAsync(Guid itemId, DateOnly date, CancellationToken cancellationToken)
    {
        if (await FindEffectiveAsync(itemId, date, cancellationToken).ConfigureAwait(false) is not { } routing)
        {
            return null;
        }

        var operations = await reader.ListOperationsAsync(routing.Id, cancellationToken).ConfigureAwait(false);
        var centerIds = operations.Select(o => o.WorkCenterId).Distinct().ToList();
        var byId = (await centers.ListAsync(c => centerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        return new CostingRouting(routing.Id, [.. operations.Select(o => ToCosting(o, byId.GetValueOrDefault(o.WorkCenterId)))]);
    }

    /// <summary>Gets the active routing of the item valid on the date: the default one, else the newest.</summary>
    /// <param name="itemId">The item.</param>
    /// <param name="date">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The routing, or null.</returns>
    public async Task<ManufacturingRouting?> FindEffectiveAsync(Guid itemId, DateOnly date, CancellationToken cancellationToken)
    {
        var rows = await routings.ListAsync(r => r.ItemId == itemId && r.Status == ManufacturingVocabulary.Active, cancellationToken).ConfigureAwait(false);
        return rows
            .Where(r => (r.EffectiveFrom is null || r.EffectiveFrom <= date) && (r.EffectiveTo is null || r.EffectiveTo >= date))
            .OrderByDescending(r => r.IsDefault).ThenByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id).FirstOrDefault();
    }

    private static CostingOperation ToCosting(ManufacturingOperation operation, ManufacturingWorkCenter? center) => new(
        operation.Id,
        operation.OperationCode,
        operation.Name,
        center?.CostCenterId,
        operation.IsSubcontracted,
        operation.SubcontractUnitCost,
        operation.SetupTimeMinutes,
        operation.RunTimeMinutesPerUnit,
        operation.LaborTimeMinutesPerUnit,
        center?.HourlyCostRate ?? 0m,
        center?.HourlySetupCostRate ?? 0m,
        center?.HourlyMachineRunCostRate ?? 0m,
        center?.HourlyOverheadRate ?? 0m);
}
