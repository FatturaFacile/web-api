// <copyright file="BulkGenerateWarehouseLocationsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Handles <see cref="BulkGenerateWarehouseLocationsCommand"/> (the legacy "LocationTopologyService::bulkGenerate"): every bin gets the
/// barcode "warehouse-zone-aisle-rack-shelf-bin" and coordinates on a grid, and nothing is created when one barcode is taken.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="bins">The bins.</param>
/// <param name="builder">The location builder.</param>
/// <param name="access">The manager check.</param>
public sealed class BulkGenerateWarehouseLocationsCommandHandler(
    IRepository<Warehouse> warehouses,
    IRepository<WarehouseBin> bins,
    WarehouseLocationBuilder builder,
    InventoryManagerAccess access)
    : IRequestHandler<BulkGenerateWarehouseLocationsCommand, BulkLocationsResultDto>
{
    private const decimal DefaultSpacing = 2m;
    private const decimal ShelfHeight = 1.5m;
    private const int ReportedBins = 50;
    private const int ListedClashes = 5;

    /// <inheritdoc/>
    public Task<BulkLocationsResultDto> Handle(BulkGenerateWarehouseLocationsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Code(char prefix, int number) => prefix.ToString(CultureInfo.InvariantCulture) + number.ToString("00", CultureInfo.InvariantCulture);

    private static WarehouseLocationSpec Specify(BulkGenerateWarehouseLocationsCommand command, string zoneCode, LayoutSlot slot, string barcode, decimal spacing) =>
        new(
            zoneCode,
            command.ZoneName.Value,
            command.ZoneType.Value ?? WarehouseZone.StorageType,
            Code('A', slot.Aisle),
            Code('R', slot.Rack),
            Code('S', slot.Shelf) + "-" + Code('B', slot.Bin),
            barcode)
        {
            StorageType = command.StorageType.Value ?? WarehouseBin.DefaultStorageType,
            MaxWeightKg = command.MaxWeightKg.Value,
            MaxVolumeCbm = command.MaxVolumeCbm.Value,
            MaxQuantity = command.MaxQuantity.Value,
            MaxHandlingUnits = command.MaxHandlingUnits.Value,
            LengthCm = command.LengthCm.Value,
            WidthCm = command.WidthCm.Value,
            HeightCm = command.HeightCm.Value,
            CoordX = slot.Aisle * spacing * 3m,
            CoordY = slot.Rack * spacing,
            CoordZ = (slot.Shelf - 1) * ShelfHeight,
            MinTempC = command.MinTempC.Value,
            MaxTempC = command.MaxTempC.Value,
            IsHazmatAllowed = command.IsHazmatAllowed.Value ?? false,
            AbcVelocityClass = command.AbcVelocityClass.Value,
        };

    private async Task<BulkLocationsResultDto> HandleCoreAsync(BulkGenerateWarehouseLocationsCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var warehouse = await warehouses.GetByIdAsync(command.WarehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), command.WarehouseId);
        var zoneCode = command.ZoneCode.Value!;
        var spacing = command.Spacing.Value ?? DefaultSpacing;
        var plan = new List<(WarehouseLocationSpec Spec, string Path)>();
        for (var aisle = 1; aisle <= command.Aisles.Value; aisle++)
        {
            for (var rack = 1; rack <= command.Racks.Value; rack++)
            {
                for (var shelf = 1; shelf <= command.Shelves.Value; shelf++)
                {
                    for (var bin = 1; bin <= command.Bins.Value; bin++)
                    {
                        var path = string.Join('-', warehouse.Code, zoneCode, Code('A', aisle), Code('R', rack), Code('S', shelf), Code('B', bin));
                        plan.Add((Specify(command, zoneCode, new LayoutSlot(aisle, rack, shelf, bin), path, spacing), path));
                    }
                }
            }
        }

        var barcodes = plan.ConvertAll(p => p.Path);
        if (barcodes.Exists(b => b.Length > WarehouseBin.BarcodeMaxLength))
        {
            throw new FieldRuleViolationException(
                "inventory_bin_barcode_too_long",
                "zone_code",
                "The generated bin barcodes must not be greater than " + WarehouseBin.BarcodeMaxLength.ToString(CultureInfo.InvariantCulture) + " characters.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["max"] = WarehouseBin.BarcodeMaxLength });
        }

        var clashes = (await bins.ListAsync(b => barcodes.Contains(b.Barcode), cancellationToken).ConfigureAwait(false)).Select(b => b.Barcode).Order(StringComparer.Ordinal).ToList();
        if (clashes.Count > 0)
        {
            var listed = string.Join(", ", clashes.Take(ListedClashes)) + (clashes.Count > ListedClashes ? ", ..." : string.Empty);
            throw new FieldRuleViolationException(
                "inventory_bin_barcodes_exist",
                "aisles",
                "Bin barcodes already exist: " + listed + ".",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["barcodes"] = listed });
        }

        var created = new List<BulkLocationDto>(Math.Min(plan.Count, ReportedBins));
        foreach (var (spec, path) in plan)
        {
            var bin = await builder.AddBinAsync(warehouse, spec, cancellationToken).ConfigureAwait(false);
            if (created.Count < ReportedBins)
            {
                created.Add(new BulkLocationDto(bin.Id, path, bin.Barcode));
            }
        }

        return new BulkLocationsResultDto(plan.Count, created);
    }

    private sealed record LayoutSlot(int Aisle, int Rack, int Shelf, int Bin);
}
