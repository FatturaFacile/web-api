// <copyright file="PackingWorkflow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.LoadUnits;
using FatturaFacile.Application.Wms.Scanning.Decoding;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Scanning.Workflows;

/// <summary>
/// Packing: open or scan a container, scan the items into it, weigh and seal it.
/// </summary>
/// <param name="support">The shared steps.</param>
/// <param name="sender">The command sender.</param>
public sealed class PackingWorkflow(ScanFlowSupport support, ISender sender) : IScanWorkflow
{
    private const decimal WeightTolerance = 0.05m;

    /// <inheritdoc />
    public string Workflow => WmsScanWorkflows.Packing;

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
        return data.Action switch
        {
            "open" => OpenAsync(data, cancellationToken),
            "seal" => SealAsync(data, cancellationToken),
            _ => PackAsync(data, cancellationToken),
        };
    }

    private static Dictionary<string, object?> Present(LoadUnitDto unit) =>
        ScanValues.Of(("id", unit.Id), ("lpn", unit.Lpn), ("sscc", unit.Sscc), ("status", unit.Status), ("bin_id", unit.BinId), ("rollup", unit.Metrics));

    private static bool Mismatches(LoadUnitDto unit, decimal? reading)
    {
        var expected = unit.Metrics.GrossWeightKg;
        return reading is { } weighed && expected > 0m && Math.Abs(weighed - expected) > expected * WeightTolerance;
    }

    private async Task<ScanVerdict> VerifyCoreAsync(ScanFlowData data, DecodedScan scan, ScanResolution resolution, CancellationToken cancellationToken)
    {
        var step = data.Step ?? "container";
        var id = data.LoadUnitId ?? (string.Equals(step, "container", StringComparison.Ordinal) ? resolution.LoadUnit?.Id : null);
        var unit = await UnitAsync(id, scan.Normalized, cancellationToken).ConfigureAwait(false);
        switch (step)
        {
            case "item":
                var (item, warnings) = await AssertPackableAsync(unit, scan, resolution, data, cancellationToken).ConfigureAwait(false);
                return ScanFlowSupport.Passed(
                    "item_ok",
                    warnings,
                    "item",
                    ScanValues.Of(("sku", item.Sku), ("quantity", ScanFlowSupport.Quantity(data, scan))),
                    ScanValues.Of(("quantity", ScanFlowSupport.Quantity(data, scan)), ("expiry", resolution.Expiry)));
            case "weight":
                var expected = unit.Metrics.GrossWeightKg;
                var result = ScanValues.Of(("expected_gross_weight_kg", expected), ("gross_weight_kg", data.GrossWeightKg));
                return Mismatches(unit, data.GrossWeightKg)
                    ? ScanVerdict.Warning("weight_mismatch", "seal", ScanValues.Of(("expected", expected), ("weight", data.GrossWeightKg)), result, result)
                    : ScanVerdict.Success("weight_ok", "seal", ScanValues.Of(("weight", data.GrossWeightKg ?? expected)), result);
            default:
                return ScanVerdict.Success("container_ok", "item", ScanValues.Of(("sscc", unit.Sscc)), ScanValues.Of(("load_unit", Present(unit))));
        }
    }

    private async Task<LoadUnitDto> UnitAsync(Guid? id, string code, CancellationToken cancellationToken) =>
        id is { } unit
            ? await sender.Send(new GetLoadUnitQuery(unit), cancellationToken).ConfigureAwait(false)
            : throw ScanRefusedException.Because("unknown_load_unit", ScanValues.Of(("code", code)));

    private async Task<(ScannedItemInfo Item, List<string> Warnings)> AssertPackableAsync(
        LoadUnitDto unit,
        DecodedScan scan,
        ScanResolution resolution,
        ScanFlowData data,
        CancellationToken cancellationToken)
    {
        if (unit.Status is not (WmsLoadUnitStatuses.Open or WmsLoadUnitStatuses.Staged))
        {
            throw ScanRefusedException.Because("container_closed", ScanValues.Of(("sscc", unit.Sscc)));
        }

        var (item, warnings) = ScanFlowSupport.Usable(resolution);
        var quantity = ScanFlowSupport.Quantity(data, scan);
        var onHand = await support.OnHandAsync(unit.BinId, item.Id, resolution.Lot?.Id, cancellationToken).ConfigureAwait(false);
        return onHand < quantity
            ? throw ScanRefusedException.Because("not_enough_stock", ScanValues.Of(("available", onHand), ("quantity", quantity)))
            : (item, warnings);
    }

    private async Task<ScanVerdict> OpenAsync(ScanFlowData data, CancellationToken cancellationToken)
    {
        var (bin, place) = await support.BinAsync(data.BinCode, cancellationToken).ConfigureAwait(false);
        var unit = await sender.Send(
            new CreateLoadUnitCommand
            {
                WarehouseId = new Optional<Guid?>(place.WarehouseId),
                BinId = new Optional<Guid?>(bin.Id),
                ContainerType = new Optional<string?>(data.ContainerType ?? WmsContainerTypes.Carton),
            },
            cancellationToken).ConfigureAwait(false);
        await support.SaveAsync(cancellationToken).ConfigureAwait(false);
        return ScanVerdict.Success("container_opened", "item", ScanValues.Of(("sscc", unit.Sscc)), ScanValues.Of(("load_unit", Present(unit))));
    }

    private async Task<ScanVerdict> PackAsync(ScanFlowData data, CancellationToken cancellationToken)
    {
        var (scan, resolution) = await support.ReadAsync(data.Scan, data.WarehouseId, cancellationToken).ConfigureAwait(false);
        var unit = await UnitAsync(data.LoadUnitId, scan.Normalized, cancellationToken).ConfigureAwait(false);
        var (item, warnings) = await AssertPackableAsync(unit, scan, resolution, data, cancellationToken).ConfigureAwait(false);
        var quantity = ScanFlowSupport.Quantity(data, scan);
        var packed = await sender.Send(
            new PackLoadUnitCommand(unit.Id)
            {
                StockItemId = new Optional<Guid?>(item.Id),
                LotId = new Optional<Guid?>(resolution.Lot?.Id),
                Quantity = new Optional<decimal?>(quantity),
            },
            cancellationToken).ConfigureAwait(false);
        await support.SaveAsync(cancellationToken).ConfigureAwait(false);
        return ScanFlowSupport.Passed("packed", warnings, "item", ScanValues.Of(("quantity", quantity), ("sku", item.Sku)), ScanValues.Of(("load_unit", Present(packed))));
    }

    private async Task<ScanVerdict> SealAsync(ScanFlowData data, CancellationToken cancellationToken)
    {
        var unit = await UnitAsync(data.LoadUnitId, data.Scan ?? string.Empty, cancellationToken).ConfigureAwait(false);
        var mismatch = Mismatches(unit, data.GrossWeightKg);
        var sealedUnit = await sender.Send(new SealLoadUnitCommand(unit.Id) { SealNumber = new Optional<string?>(data.SealNumber) }, cancellationToken)
            .ConfigureAwait(false);
        await support.SaveAsync(cancellationToken).ConfigureAwait(false);
        return ScanFlowSupport.Passed(
            "sealed",
            mismatch ? ["weight_mismatch"] : [],
            next: null,
            ScanValues.Of(("sscc", sealedUnit.Sscc), ("expected", unit.Metrics.GrossWeightKg), ("weight", data.GrossWeightKg)),
            ScanValues.Of(("load_unit", Present(sealedUnit)), ("ready_for_dispatch", true)));
    }
}
