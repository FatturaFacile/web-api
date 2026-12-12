// <copyright file="MoveLoadUnitCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Bins;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Handles <see cref="MoveLoadUnitCommand"/> (Laravel "LoadUnitService::move"): the whole load must fit in the destination, the
/// stock follows in the same transaction and every nested unit changes bin with its carrier.
/// </summary>
/// <param name="scope">The unit steps.</param>
/// <param name="units">The load units.</param>
/// <param name="bins">The bins.</param>
/// <param name="family">The nested units.</param>
/// <param name="guard">The placement guard.</param>
/// <param name="metrics">The weight roll-up.</param>
/// <param name="capacity">The occupancy of the bins.</param>
/// <param name="mover">The stock movements.</param>
public sealed class MoveLoadUnitCommandHandler(
    LoadUnitScope scope,
    IRepository<LoadUnit> units,
    IRepository<WarehouseBin> bins,
    LoadUnitFamily family,
    LoadUnitPlacementGuard guard,
    LoadUnitMetricsBuilder metrics,
    WarehouseCapacityService capacity,
    LoadUnitStockMover mover)
    : IRequestHandler<MoveLoadUnitCommand, LoadUnitDto>
{
    private static readonly string[] KeptStatuses = [WmsLoadUnitStatuses.Sealed, WmsLoadUnitStatuses.Damaged];

    private static readonly string[] Relocatable =
    [
        WmsLoadUnitStatuses.Created,
        WmsLoadUnitStatuses.Open,
        WmsLoadUnitStatuses.Stored,
        WmsLoadUnitStatuses.InTransit,
        WmsLoadUnitStatuses.Staged,
        WmsLoadUnitStatuses.Sealed,
    ];

    /// <inheritdoc/>
    public Task<LoadUnitDto> Handle(MoveLoadUnitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string StatusAtBin(string binType, string current) => binType switch
    {
        "staging" or "shipping" => WmsLoadUnitStatuses.Staged,
        "transit" => WmsLoadUnitStatuses.InTransit,
        _ => KeptStatuses.Contains(current, StringComparer.Ordinal) ? current : WmsLoadUnitStatuses.Stored,
    };

    private async Task<LoadUnitDto> HandleCoreAsync(MoveLoadUnitCommand command, CancellationToken cancellationToken)
    {
        var unit = await scope.LoadAsync(command.LoadUnitId, cancellationToken).ConfigureAwait(false);
        var sourceId = unit.BinId;
        var source = sourceId is { } from ? await bins.GetByIdAsync(from, cancellationToken).ConfigureAwait(false) : null;
        if (command.ScannedSourceBarcode.Value is { Length: > 0 } scanned && !string.Equals(source?.Barcode, scanned, StringComparison.OrdinalIgnoreCase))
        {
            throw LoadUnitActionErrors.ScanMismatch();
        }

        var destinationId = command.DestinationBinId.Value!.Value;
        var destination = await bins.GetByIdAsync(destinationId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.LoadUnitBinOtherWarehouse(destinationId.ToString());
        if (WmsLoadUnitStatuses.Terminal.Contains(unit.Status, StringComparer.Ordinal))
        {
            throw LoadUnitActionErrors.StatusNotAllowed(unit.Status);
        }

        if (unit.ParentLoadUnitId is not null)
        {
            throw LoadUnitActionErrors.MoveNested();
        }

        if (source is null)
        {
            throw LoadUnitActionErrors.WithoutBin();
        }

        if (source.Id == destination.Id)
        {
            return await scope.PresentAsync(unit, cancellationToken).ConfigureAwait(false);
        }

        await EnsureFitsAsync(unit, destination, cancellationToken).ConfigureAwait(false);
        var ids = await family.IdsAsync(unit.Id, cancellationToken).ConfigureAwait(false);
        await mover.MoveAsync(unit, ids, source, destination, cancellationToken).ConfigureAwait(false);

        var status = StatusAtBin(destination.BinType, unit.Status);
        foreach (var id in ids)
        {
            var member = id == unit.Id ? unit : await scope.LoadAsync(id, cancellationToken).ConfigureAwait(false);
            member.MoveTo(destination.Id);
            if (Relocatable.Contains(member.Status, StringComparer.Ordinal))
            {
                member.ChangeStatus(status);
            }

            units.Update(member);
        }

        await scope.SaveAsync(unit, cancellationToken).ConfigureAwait(false);
        return await scope.PresentAsync(unit, cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureFitsAsync(LoadUnit unit, WarehouseBin destination, CancellationToken cancellationToken)
    {
        var gross = (await metrics.BuildAsync([unit], cancellationToken).ConfigureAwait(false))[unit.Id].GrossWeightKg;
        var description = await capacity.DescribeAsync([destination], cancellationToken).ConfigureAwait(false);
        var stored = decimal.Parse(description[0].Occupancy.WeightKg, System.Globalization.CultureInfo.InvariantCulture);
        var reason = await guard.RejectionAsync(unit, gross, destination, stored, cancellationToken).ConfigureAwait(false);
        if (reason is not null)
        {
            var max = string.Equals(reason, "bin_units_full", StringComparison.Ordinal) ? string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{destination.MaxHandlingUnits}") : string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{destination.MaxWeightKg}");
            throw LoadUnitActionErrors.Rejected(reason, destination.Code, max);
        }
    }
}
