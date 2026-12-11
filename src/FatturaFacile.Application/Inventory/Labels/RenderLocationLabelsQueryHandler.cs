// <copyright file="RenderLocationLabelsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// Handles <see cref="RenderLocationLabelsQuery"/>: the ZPL labels of the bins, ordered by their location path (the warehouse,
/// zone, aisle, rack and bin codes). The PDF sheet needs the document renderer for barcodes, which is not ported, so it is
/// refused.
/// </summary>
/// <param name="bins">The bins.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="locator">The bin locator.</param>
public sealed class RenderLocationLabelsQueryHandler(IRepository<WarehouseBin> bins, IRepository<Warehouse> warehouses, BinLocator locator)
    : IRequestHandler<RenderLocationLabelsQuery, LocationLabelFile>
{
    private const string DefaultSize = "100x50";

    /// <inheritdoc/>
    public Task<LocationLabelFile> Handle(RenderLocationLabelsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string PathOf(WarehouseBin bin, IReadOnlyDictionary<Guid, BinLocation> locations, Dictionary<Guid, string> warehouseCodes)
    {
        if (!locations.TryGetValue(bin.Id, out var location))
        {
            return bin.Code;
        }

        var warehouse = warehouseCodes.GetValueOrDefault(location.WarehouseId);
        return string.Join('-', new[] { warehouse, location.ZoneCode, location.AisleCode, location.RackCode, bin.Code }.Where(part => !string.IsNullOrEmpty(part)));
    }

    private async Task<LocationLabelFile> HandleCoreAsync(RenderLocationLabelsQuery query, CancellationToken cancellationToken)
    {
        if (!string.Equals(query.Format.Value, "zpl", StringComparison.Ordinal))
        {
            throw InventoryErrors.PdfNotAvailable();
        }

        var wanted = query.BinIds.Value!.Select(Guid.Parse).Distinct().ToArray();
        var rows = await bins.ListAsync(b => wanted.Contains(b.Id), cancellationToken).ConfigureAwait(false);
        var locations = await locator.LocateAsync(wanted, cancellationToken).ConfigureAwait(false);
        var warehouseIds = locations.Values.Select(l => l.WarehouseId).Distinct().ToArray();
        var warehouseCodes = (await warehouses.ListAsync(w => warehouseIds.Contains(w.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(w => w.Id, w => w.Code);
        var labels = rows
            .Select(bin => (Path: PathOf(bin, locations, warehouseCodes), bin.Barcode))
            .OrderBy(label => label.Path, StringComparer.Ordinal)
            .ToList();
        var size = (query.Size.Value ?? DefaultSize).Split('x');
        var zpl = LocationLabelZplWriter.Write(labels, int.Parse(size[0], CultureInfo.InvariantCulture), int.Parse(size[1], CultureInfo.InvariantCulture));
        return new LocationLabelFile("location-labels.zpl", "text/plain; charset=UTF-8", Encoding.UTF8.GetBytes(zpl));
    }
}
