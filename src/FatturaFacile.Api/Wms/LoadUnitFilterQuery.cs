// <copyright file="LoadUnitFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// The optional filters of the load unit listing, bound from the query string.
/// </summary>
public sealed class LoadUnitFilterQuery
{
    /// <summary>Gets or sets the warehouse to keep.</summary>
    [FromQuery(Name = "warehouse_id")]
    public string? WarehouseId { get; set; }

    /// <summary>Gets or sets the bin to keep.</summary>
    [FromQuery(Name = "bin_id")]
    public string? BinId { get; set; }

    /// <summary>Gets or sets the status to keep.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }

    /// <summary>Gets or sets the container type to keep.</summary>
    [FromQuery(Name = "container_type")]
    public string? ContainerType { get; set; }

    /// <summary>Gets or sets part of the license plate number or the SSCC.</summary>
    [FromQuery(Name = "search")]
    public string? Search { get; set; }
}
