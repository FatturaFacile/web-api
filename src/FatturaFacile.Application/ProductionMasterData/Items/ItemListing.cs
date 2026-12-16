// <copyright file="ItemListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>The grid columns.</summary>
public static class ItemListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<ManufacturingItem> Columns { get; } = new GridColumnMap<ManufacturingItem>()
        .Add("id", x => x.Id)
        .Add("item_code", x => x.ItemCode)
        .Add("name", x => x.Name)
        .Add("item_type", x => x.ItemType)
        .Add("uom", x => x.Uom)
        .Add("standard_cost", x => x.StandardCost)
        .Add("lead_time_days", x => x.LeadTimeDays)
        .Add("is_active", x => x.IsActive)
        .Add("created_at", x => x.CreatedAt);
}
