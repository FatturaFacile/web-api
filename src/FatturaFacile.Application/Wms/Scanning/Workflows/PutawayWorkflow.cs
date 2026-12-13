// <copyright file="PutawayWorkflow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Putaway;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.LoadUnits;
using FatturaFacile.Application.Wms.Scanning.Decoding;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Scanning.Workflows;

/// <summary>
/// Putaway: the goods (a load unit, or an item in a bin), then the destination among the suggested bins.
/// </summary>
/// <param name="support">The shared steps.</param>
/// <param name="units">The load units.</param>
/// <param name="sender">The command sender.</param>
public sealed class PutawayWorkflow(ScanFlowSupport support, IRepository<LoadUnit> units, ISender sender) : IScanWorkflow
{
    private const int Suggestions = 5;

    /// <inheritdoc />
    public string Workflow => WmsScanWorkflows.Putaway;

    /// <inheritdoc />
    public Task<ScanVerdict> VerifyAsync(ScanFlowData data, DecodedScan scan, ScanResolution resolution, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(scan);
        ArgumentNullException.ThrowIfNull(resolution);
        return VerifyCoreAsync(data, scan, resolution, cancellationToken);
    }

    /// <inheritdoc />
    public Task<ScanVerdict> CommitAsync(ScanFlowData data, ScanCommitContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        return CommitCoreAsync(data, cancellationToken);
    }

    private async Task<ScanVerdict> VerifyCoreAsync(ScanFlowData data, DecodedScan scan, ScanResolution resolution, CancellationToken cancellationToken)
    {
        if (string.Equals(data.Step, "destination", StringComparison.Ordinal))
        {
            var from = await SourceAsync(data, cancellationToken).ConfigureAwait(false);
            var (bin, _) = await support.BinAsync(scan.Attribute("location") ?? scan.Normalized, cancellationToken).ConfigureAwait(false);
            await AssertDestinationAsync(data, from, bin.Id, bin.Code, cancellationToken).ConfigureAwait(false);
            return ScanVerdict.Success(
                "destination_ok",
                parameters: ScanValues.Of(("code", bin.Code)),
                data: ScanValues.Of(("bin", ScanValues.Of(("id", bin.Id), ("code", bin.Code)))));
        }

        if (resolution.LoadUnit is { } unit)
        {
            data = data with { LoadUnitId = unit.Id };
        }
        else
        {
            var (item, warnings) = ScanFlowSupport.Usable(resolution);
            if (warnings.Contains("lot_quarantined", StringComparer.Ordinal))
            {
                throw ScanRefusedException.Because("lot_quarantined", details: ScanValues.Of(("expiry", resolution.Expiry)));
            }

            data = data with { StockItemId = item.Id, LotId = data.LotId ?? resolution.Lot?.Id, Quantity = ScanFlowSupport.Quantity(data, scan) };
        }

        var source = await SourceAsync(data, cancellationToken).ConfigureAwait(false);
        var suggestions = await SuggestAsync(source, cancellationToken).ConfigureAwait(false);
        return suggestions.Count == 0
            ? throw ScanRefusedException.Because("no_putaway_location")
            : ScanVerdict.Success(
                "source_ok",
                "destination",
                ScanValues.Of(("code", suggestions[0].Code)),
                ScanValues.Of(("source", source.Summary), ("suggestions", suggestions.Select(s => ScanValues.Of(("bin_id", s.BinId), ("code", s.Code))).ToList()), ("expiry", resolution.Expiry)));
    }

    private async Task<ScanVerdict> CommitCoreAsync(ScanFlowData data, CancellationToken cancellationToken)
    {
        var source = await SourceAsync(data, cancellationToken).ConfigureAwait(false);
        var (destination, _) = await support.BinAsync(data.DestinationBinCode, cancellationToken).ConfigureAwait(false);
        await AssertDestinationAsync(data, source, destination.Id, destination.Code, cancellationToken).ConfigureAwait(false);
        if (source.LoadUnitId is { } unitId)
        {
            _ = await sender.Send(new MoveLoadUnitCommand(unitId) { DestinationBinId = new Optional<Guid?>(destination.Id) }, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            _ = await sender.Send(
                new ExecutePutawayCommand
                {
                    SourceBinId = new Optional<Guid?>(source.BinId),
                    DestinationBinId = new Optional<Guid?>(destination.Id),
                    StockItemId = new Optional<Guid?>(source.ItemId),
                    LotId = new Optional<Guid?>(source.LotId),
                    Quantity = new Optional<decimal?>(source.Quantity),
                    WarehouseId = new Optional<Guid?>(source.WarehouseId),
                },
                cancellationToken).ConfigureAwait(false);
        }

        await support.SaveAsync(cancellationToken).ConfigureAwait(false);
        return ScanVerdict.Success("putaway_done", parameters: ScanValues.Of(("code", destination.Code)), data: ScanValues.Of(("destination_bin_id", destination.Id)));
    }

    private async Task<Source> SourceAsync(ScanFlowData data, CancellationToken cancellationToken)
    {
        if (data.LoadUnitId is { } unitId)
        {
            var unit = await units.GetByIdAsync(unitId, cancellationToken).ConfigureAwait(false);
            if (unit?.BinId is not { } unitBin)
            {
                throw ScanRefusedException.Because("unknown_load_unit", ScanValues.Of(("code", unitId)));
            }

            var summary = ScanValues.Of(("type", "load_unit"), ("id", unit.Id), ("lpn", unit.Lpn), ("sscc", unit.Sscc), ("bin_id", unitBin));
            return new Source(unit.Id, unitBin, Guid.Empty, LotId: null, 0m, unit.WarehouseId, summary);
        }

        if (data.StockItemId is not { } itemId || data.SourceBinCode is null)
        {
            throw ScanRefusedException.Because("source_incomplete");
        }

        var (bin, place) = await support.BinAsync(data.SourceBinCode, cancellationToken).ConfigureAwait(false);
        var quantity = data.Quantity ?? 1m;
        var onHand = await support.OnHandAsync(bin.Id, itemId, data.LotId, cancellationToken).ConfigureAwait(false);
        if (onHand < quantity)
        {
            throw ScanRefusedException.Because("not_enough_stock", ScanValues.Of(("available", onHand), ("quantity", quantity)));
        }

        var itemSummary = ScanValues.Of(("type", "item"), ("stock_item_id", itemId), ("lot_id", data.LotId), ("quantity", quantity), ("bin_id", bin.Id));
        return new Source(LoadUnitId: null, bin.Id, itemId, data.LotId, quantity, place.WarehouseId ?? Guid.Empty, itemSummary);
    }

    private async Task<IReadOnlyList<(Guid BinId, string Code)>> SuggestAsync(Source source, CancellationToken cancellationToken)
    {
        if (source.LoadUnitId is { } unitId)
        {
            var found = await sender.Send(new GetLoadUnitPutawaySuggestionsQuery(unitId, Suggestions.ToString(CultureInfo.InvariantCulture)), cancellationToken)
                .ConfigureAwait(false);
            return [.. found.Select(s => (s.BinId, s.Code))];
        }

        var suggested = await sender.Send(
            new SuggestPutawayQuery
            {
                WarehouseId = new Optional<Guid?>(source.WarehouseId),
                StockItemId = new Optional<Guid?>(source.ItemId),
                LotId = new Optional<Guid?>(source.LotId),
                Quantity = new Optional<decimal?>(source.Quantity),
                SourceBinId = new Optional<Guid?>(source.BinId),
                Limit = new Optional<int?>(Suggestions),
            },
            cancellationToken).ConfigureAwait(false);
        return [.. suggested.Select(s => (s.BinId, s.Code))];
    }

    private async Task AssertDestinationAsync(ScanFlowData data, Source source, Guid destinationId, string code, CancellationToken cancellationToken)
    {
        if (destinationId == source.BinId)
        {
            throw ScanRefusedException.Because("same_bin");
        }

        if (data.AllowOverride == true)
        {
            return;
        }

        var allowed = (await SuggestAsync(source, cancellationToken).ConfigureAwait(false)).Select(s => s.BinId).ToList();
        if (!allowed.Contains(destinationId))
        {
            throw ScanRefusedException.Because("wrong_bin", ScanValues.Of((nameof(code), code)), ScanValues.Of(("allowed_bin_ids", allowed)), "destination");
        }
    }

    private sealed record Source(Guid? LoadUnitId, Guid BinId, Guid ItemId, Guid? LotId, decimal Quantity, Guid WarehouseId, IReadOnlyDictionary<string, object?> Summary);
}
