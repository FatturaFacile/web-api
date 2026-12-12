// <copyright file="ShipmentFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// The list filters of shipments and pallet builds.
/// </summary>
public sealed class ShipmentFilterQuery
{
    /// <summary>Gets or sets the warehouse.</summary>
    [FromQuery(Name = "warehouse_id")]
    public string? WarehouseId { get; set; }

    /// <summary>Gets or sets the state.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }

    /// <summary>Gets or sets the search text.</summary>
    [FromQuery(Name = "search")]
    public string? Search { get; set; }
}
