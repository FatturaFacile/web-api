// <copyright file="WaveFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// The optional filters of the WMS wave listing, bound from the query string.
/// </summary>
public sealed class WaveFilterQuery
{
    /// <summary>Gets or sets the warehouse to keep.</summary>
    [FromQuery(Name = "warehouse_id")]
    public string? WarehouseId { get; set; }

    /// <summary>Gets or sets the status to keep.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }
}
