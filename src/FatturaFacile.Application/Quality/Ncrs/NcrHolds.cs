// <copyright file="NcrHolds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Lots;
using FatturaFacile.Application.Inventory.ShelfLife;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Quality.Inspections;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>Quarantines the goods of an NCR and releases them when they are used as they are.</summary>
/// <param name="lots">The lots.</param>
/// <param name="items">The stock items.</param>
/// <param name="bins">The bins.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="quarantine">The quarantine bins.</param>
/// <param name="transfers">The bin transfers.</param>
/// <param name="restrictions">The lot restrictions.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="inspectionHolds">The holds of the inspections.</param>
/// <param name="currentUser">The current user.</param>
#pragma warning disable S107 // The stock, lot and inspection stores a quarantine touches.
public sealed class NcrHolds(
    IRepository<StockLot> lots,
    IRepository<StockItem> items,
    IRepository<WarehouseBin> bins,
    BinLocator locator,
    QuarantineLocationResolver quarantine,
    StockTransferExecutor transfers,
    StockLotRestrictions restrictions,
    IRepository<QualityInspection> inspections,
    InspectionLotHolds inspectionHolds,
    ICurrentUserService currentUser)
#pragma warning restore S107
{
    private const string HoldPrefix = "NCR ";

    /// <summary>Moves the quantity to the quarantine bin of its warehouse and holds the lot.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task QuarantineAsync(QualityNonconformity record, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return QuarantineCoreAsync(record, cancellationToken);
    }

    /// <summary>Releases the goods: a failed inspection becomes a conditional pass and the hold of the NCR is lifted.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <param name="notes">The concession.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReleaseAsync(QualityNonconformity record, string notes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return ReleaseCoreAsync(record, notes, cancellationToken);
    }

    private static bool HoldsFor(StockLot lot, QualityNonconformity record) =>
        string.Equals(lot.ComplianceStatus, StockLot.ComplianceQuarantine, StringComparison.Ordinal)
        && string.Equals(lot.BlockReason, HoldPrefix + record.Number, StringComparison.Ordinal);

    private async Task QuarantineCoreAsync(QualityNonconformity record, CancellationToken cancellationToken)
    {
        if (record.StockLotId is not { } lotId || await lots.GetByIdAsync(lotId, cancellationToken).ConfigureAwait(false) is not { } lot)
        {
            return;
        }

        await MoveAsync(record, lot, cancellationToken).ConfigureAwait(false);
        if (!lot.IsQuarantined)
        {
            _ = await restrictions.RestrictAsync(lot, StockLot.ComplianceQuarantine, HoldPrefix + record.Number, cascadeDownstream: false, cancellationToken).ConfigureAwait(false);
        }

        record.IsQuarantined = true;
    }

    private async Task MoveAsync(QualityNonconformity record, StockLot lot, CancellationToken cancellationToken)
    {
        if (record.OriginLocationId is not { } originId || record.AffectedQuantity is not > 0m
            || await items.GetByIdAsync(lot.StockItemId, cancellationToken).ConfigureAwait(false) is not { } item
            || await bins.GetByIdAsync(originId, cancellationToken).ConfigureAwait(false) is not { } origin)
        {
            return;
        }

        var located = await locator.LocateAsync([originId], cancellationToken).ConfigureAwait(false);
        if (!located.TryGetValue(originId, out var location))
        {
            return;
        }

        var target = await quarantine.BinForAsync(location.WarehouseId, QuarantineLocationResolver.Quarantine, cancellationToken).ConfigureAwait(false);
        if (target.Id == originId)
        {
            return;
        }

        var transfer = new StockTransfer(
            item,
            origin,
            target,
            location.WarehouseId,
            record.AffectedQuantity.Value,
            lot.Id,
            record.UnitCost,
            StockMovement.InternalTransfer,
            nameof(QualityNonconformity),
            record.Id,
            HoldPrefix + record.Number);
        _ = await transfers.ExecuteAsync(transfer, cancellationToken).ConfigureAwait(false);
        record.QuarantineLocationId = target.Id;
    }

    private async Task ReleaseCoreAsync(QualityNonconformity record, string notes, CancellationToken cancellationToken)
    {
        if (record.InspectionId is { } inspectionId
            && await inspections.GetByIdAsync(inspectionId, cancellationToken).ConfigureAwait(false) is { } inspection
            && string.Equals(inspection.Result, QualityInspectionVocabulary.Fail, StringComparison.Ordinal))
        {
            inspection.Result = QualityInspectionVocabulary.ConditionalPass;
            inspection.ConcessionNotes = notes;
            inspection.ConcededBy = currentUser.UserId;
            inspection.BlocksRelease = false;
            inspections.Update(inspection);
            await inspectionHolds.ReleaseLotAsync(inspection, cancellationToken).ConfigureAwait(false);
        }

        if (record.IsQuarantined && record.StockLotId is { } lotId
            && await lots.GetByIdAsync(lotId, cancellationToken).ConfigureAwait(false) is { } lot
            && HoldsFor(lot, record))
        {
            await restrictions.ReleaseAsync(lot, HoldPrefix + record.Number, cascadeDownstream: false, cancellationToken).ConfigureAwait(false);
        }

        record.IsQuarantined = false;
    }
}
