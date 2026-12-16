// <copyright file="AssetRegisterHistoryReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AssetManagement.Register;

/// <summary>Reads what happened to the assets of the register: charges, disposals and improvements.</summary>
/// <param name="schedules">The depreciation schedules.</param>
/// <param name="disposals">The disposals.</param>
/// <param name="improvements">The improvements.</param>
/// <param name="orders">The work orders.</param>
public sealed class AssetRegisterHistoryReader(
    IRepository<DepreciationSchedule> schedules,
    IRepository<AssetDisposal> disposals,
    IRepository<AssetImprovement> improvements,
    IRepository<MaintenanceWorkOrder> orders)
{
    private const string CompletedStatus = "completed";

    /// <summary>Reads the depreciation charges of a ledger.</summary>
    /// <param name="ids">The assets.</param>
    /// <param name="ledgerType">The ledger.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The charges by asset.</returns>
    public async Task<ILookup<Guid, DepreciationSchedule>> ChargesAsync(IReadOnlyCollection<Guid> ids, string ledgerType, CancellationToken cancellationToken)
    {
        var found = await schedules.ListAsync(s => s.LedgerType == ledgerType && ids.Contains(s.AssetId), cancellationToken).ConfigureAwait(false);
        return found.ToLookup(s => s.AssetId);
    }

    /// <summary>Reads the completed disposals.</summary>
    /// <param name="ids">The assets.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The disposals by asset.</returns>
    public async Task<ILookup<Guid, AssetDisposal>> DisposalsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var found = await disposals.ListAsync(d => ids.Contains(d.AssetId) && d.Status == CompletedStatus, cancellationToken).ConfigureAwait(false);
        return found.ToLookup(d => d.AssetId);
    }

    /// <summary>Reads the improvements and the capitalized maintenance work orders of a ledger.</summary>
    /// <param name="ids">The assets.</param>
    /// <param name="ledgerType">The ledger.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The year and amount of each, by asset.</returns>
    public async Task<ILookup<Guid, (int Year, decimal Amount)>> ImprovementsAsync(IReadOnlyCollection<Guid> ids, string ledgerType, CancellationToken cancellationToken)
    {
        var tax = string.Equals(ledgerType, AssetLedgers.Tax, StringComparison.Ordinal);
        var direct = await improvements.ListAsync(i => ids.Contains(i.AssetId) && i.Status == CompletedStatus, cancellationToken).ConfigureAwait(false);
        var upgrades = await orders.ListAsync(
            o => ids.Contains(o.AssetId) && o.CapitalizeAsUpgrade && o.Status == MaintenanceStatuses.Completed,
            cancellationToken).ConfigureAwait(false);
        return direct
            .Where(i => !tax || i.AffectsTaxBook)
            .Select(i => (i.AssetId, i.ImprovementDate.Year, i.Amount))
            .Concat(upgrades.Select(o => (o.AssetId, o.CompletedAt!.Value.Year, Amount: o.TotalCost)))
            .ToLookup(i => i.AssetId, i => (i.Year, i.Amount));
    }
}
