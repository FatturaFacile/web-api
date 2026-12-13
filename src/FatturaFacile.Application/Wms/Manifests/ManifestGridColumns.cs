// <copyright file="ManifestGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Manifests;

/// <summary>
/// The grid columns of manifests.
/// </summary>
public static class ManifestGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<WmsCarrierManifest> Map { get; } = new GridColumnMap<WmsCarrierManifest>()
        .Add("id", m => m.Id)
        .Add("manifest_number", m => m.ManifestNumber)
        .Add("manifest_date", m => m.ManifestDate)
        .Add("warehouse_id", m => m.WarehouseId)
        .Add("shipping_carrier_id", m => m.ShippingCarrierId)
        .Add("status", m => m.Status)
        .Add("shipments_count", m => m.ShipmentsCount)
        .Add("created_at", m => m.CreatedAt);
}
