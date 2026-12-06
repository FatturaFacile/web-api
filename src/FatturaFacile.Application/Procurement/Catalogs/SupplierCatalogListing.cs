// <copyright file="SupplierCatalogListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// The columns of the catalogue list that the grid protocol can sort, filter and enumerate. The minimum order quantity is
/// compared as a double because SQLite cannot order or compare decimals.
/// </summary>
public static class SupplierCatalogListing
{
    /// <summary>
    /// Gets the grid columns of the catalogue list.
    /// </summary>
    public static GridColumnMap<SupplierCatalog> Columns { get; } = new GridColumnMap<SupplierCatalog>()
        .Add("id", c => c.Id)
        .Add("supplier_id", c => c.SupplierId)
        .Add("supplier_part_number", c => c.SupplierPartNumber)
        .Add("internal_sku", c => c.InternalSku)
        .Add("name", c => c.Name)
        .Add("uom", c => c.Uom)
        .Add("lead_time_days", c => c.LeadTimeDays)
        .Add("minimum_order_quantity", c => (double)c.MinimumOrderQuantity)
        .Add("is_active", c => c.IsActive)
        .Add("created_at", c => c.CreatedAt);
}
