// <copyright file="CrossDockFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// The filters of the cross-dock order list.
/// </summary>
public sealed class CrossDockFilterQuery
{
    /// <summary>Gets the warehouse.</summary>
    [FromQuery(Name = "warehouse_id")]
    public string? WarehouseId { get; init; }

    /// <summary>Gets the status.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; init; }

    /// <summary>Gets the searched text.</summary>
    [FromQuery(Name = "search")]
    public string? Search { get; init; }
}
