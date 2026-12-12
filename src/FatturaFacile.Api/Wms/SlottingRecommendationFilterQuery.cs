// <copyright file="SlottingRecommendationFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// The optional filters of the slotting recommendation listing, bound from the query string.
/// </summary>
public sealed class SlottingRecommendationFilterQuery
{
    /// <summary>Gets or sets the warehouse to keep.</summary>
    [FromQuery(Name = "warehouse_id")]
    public string? WarehouseId { get; set; }

    /// <summary>Gets or sets the status to keep.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }

    /// <summary>Gets or sets the velocity class to keep ("A", "B" or "C").</summary>
    [FromQuery(Name = "abc_class")]
    public string? AbcClass { get; set; }

    /// <summary>Gets or sets the stock item to keep.</summary>
    [FromQuery(Name = "stock_item_id")]
    public string? StockItemId { get; set; }
}
