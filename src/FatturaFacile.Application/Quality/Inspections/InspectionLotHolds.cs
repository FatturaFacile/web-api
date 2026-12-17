// <copyright file="InspectionLotHolds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Lots;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Quarantines and releases the lots of inspections.</summary>
/// <param name="inspections">The inspections.</param>
/// <param name="lots">The stock lots.</param>
/// <param name="restrictions">The lot quarantine.</param>
public sealed class InspectionLotHolds(IRepository<QualityInspection> inspections, IRepository<StockLot> lots, StockLotRestrictions restrictions)
{
    private const string HoldPrefix = "Inspection ";

    /// <summary>Quarantines the lot of a mandatory inspection at a hold stage, unless it is already restricted.</summary>
    /// <param name="inspection">The inspection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task HoldLotAsync(QualityInspection inspection, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(inspection);
        return HoldLotCoreAsync(inspection, cancellationToken);
    }

    /// <summary>
    /// Releases the lot when an inspection quarantined it and no other inspection of the lot still blocks it. A lot restricted
    /// for any other reason stays as it is.
    /// </summary>
    /// <param name="inspection">The inspection that no longer blocks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReleaseLotAsync(QualityInspection inspection, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(inspection);
        return ReleaseLotCoreAsync(inspection, cancellationToken);
    }

    private async Task<StockLot?> LotAsync(QualityInspection inspection, CancellationToken cancellationToken) =>
        inspection.LotId is { } lotId && QualityInspectionVocabulary.HoldStages.Contains(inspection.TriggerStage, StringComparer.Ordinal)
            ? await lots.GetByIdAsync(lotId, cancellationToken).ConfigureAwait(false)
            : null;

    private async Task HoldLotCoreAsync(QualityInspection inspection, CancellationToken cancellationToken)
    {
        if (!inspection.BlocksRelease || await LotAsync(inspection, cancellationToken).ConfigureAwait(false) is not { IsQuarantined: false } lot)
        {
            return;
        }

        var reason = HoldPrefix + inspection.Number;
        _ = await restrictions.RestrictAsync(lot, StockLot.ComplianceQuarantine, reason, cascadeDownstream: false, cancellationToken).ConfigureAwait(false);
    }

    private async Task ReleaseLotCoreAsync(QualityInspection inspection, CancellationToken cancellationToken)
    {
        if (await LotAsync(inspection, cancellationToken).ConfigureAwait(false) is not { ComplianceStatus: StockLot.ComplianceQuarantine } lot
            || lot.BlockReason?.StartsWith(HoldPrefix, StringComparison.Ordinal) != true)
        {
            return;
        }

        var (id, lotId) = (inspection.Id, lot.Id);
        var holding = await inspections.ListAsync(i => i.LotId == lotId && i.Id != id && i.BlocksRelease, cancellationToken).ConfigureAwait(false);
        if (holding.Any(i => QualityInspectionVocabulary.HoldStages.Contains(i.TriggerStage, StringComparer.Ordinal)))
        {
            return;
        }

        await restrictions.ReleaseAsync(lot, HoldPrefix + inspection.Number, cascadeDownstream: false, cancellationToken).ConfigureAwait(false);
    }
}
