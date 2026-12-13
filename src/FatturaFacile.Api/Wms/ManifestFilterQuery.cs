// <copyright file="ManifestFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// The list filters of manifests.
/// </summary>
public sealed class ManifestFilterQuery
{
    /// <summary>Gets or sets the warehouse.</summary>
    [FromQuery(Name = "warehouse_id")]
    public string? WarehouseId { get; set; }

    /// <summary>Gets or sets the carrier.</summary>
    [FromQuery(Name = "shipping_carrier_id")]
    public string? ShippingCarrierId { get; set; }

    /// <summary>Gets or sets the state.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }
}
