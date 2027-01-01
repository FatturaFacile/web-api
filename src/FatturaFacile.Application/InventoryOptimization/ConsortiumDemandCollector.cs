// <copyright file="ConsortiumDemandCollector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The consortium demand collector.</summary>
/// <param name="calculations">The calculations.</param>
/// <param name="executions">The executions.</param>
public sealed class ConsortiumDemandCollector(
    ICrossTenantReader<SafetyStockCalculation> calculations,
    ICrossTenantReader<PurchaseDraftExecution> executions)
{
    /// <summary>Runs the collect async operation.</summary>
    /// <param name="memberTenantIds">The member tenant ids.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<IReadOnlyList<ConsortiumDemand>> CollectAsync(IReadOnlyCollection<Guid> memberTenantIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(memberTenantIds);
        return ReadAsync(memberTenantIds, cancellationToken);
    }

    private async Task<IReadOnlyList<ConsortiumDemand>> ReadAsync(IReadOnlyCollection<Guid> memberTenantIds, CancellationToken cancellationToken)
    {
        var ids = memberTenantIds.ToArray();
        var rows = await calculations.ListAsync(c => c.TenantId != null && ids.Contains(c.TenantId.Value), cancellationToken).ConfigureAwait(false);
        var drafted = (await executions.ListAsync(e => e.TenantId != null && ids.Contains(e.TenantId.Value), cancellationToken).ConfigureAwait(false))
            .Select(e => e.SafetyStockCalculationId)
            .ToHashSet();
        var demand = LatestCalculations.Latest(rows)
            .Where(c => c.SuggestedPoQty > 0m && !drafted.Contains(c.Id) && c.ItemSku.Length > 0)
            .GroupBy(c => (Member: c.TenantId!.Value, c.ItemSku))
            .Select(g => new ConsortiumDemand(g.Key.Member, g.Key.ItemSku, g.First().ItemName, g.Sum(c => c.SuggestedPoQty), g.Sum(c => c.SuggestedPoQty * c.UnitCost)));
        return [.. demand];
    }
}
