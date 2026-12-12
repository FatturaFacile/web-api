// <copyright file="WarehouseListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// The columns of the warehouse grids.
/// </summary>
public static class WarehouseListing
{
    /// <summary>
    /// Gets the sortable and filterable columns.
    /// </summary>
    public static GridColumnMap<Warehouse> Columns { get; } = new GridColumnMap<Warehouse>()
        .Add("id", w => w.Id)
        .Add("company_id", w => w.CompanyId)
        .Add("code", w => w.Code)
        .Add("name", w => w.Name)
        .Add("is_primary", w => w.IsPrimary)
        .Add("warehouse_type", w => w.WarehouseType)
        .Add("is_active", w => w.IsActive)
        .Add("is_virtual", w => w.IsVirtual)
        .Add("city", w => w.City)
        .Add("country", w => w.Country)
        .Add("legal_owner_type", w => w.LegalOwnerType)
        .Add("primary_state", w => w.IsPrimary ? "primary" : "secondary");
}
