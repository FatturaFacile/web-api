// <copyright file="WarrantyFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Returns;

/// <summary>
/// The query-string filters of the warranty list.
/// </summary>
public sealed class WarrantyFilterQuery
{
    /// <summary>Gets or sets the status.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }

    /// <summary>Gets or sets the product.</summary>
    [FromQuery(Name = "product_id")]
    public string? ProductId { get; set; }

    /// <summary>Gets or sets the customer.</summary>
    [FromQuery(Name = "contact_id")]
    public string? ContactId { get; set; }

    /// <summary>Gets or sets the part of the serial or lot number.</summary>
    [FromQuery(Name = "search")]
    public string? Search { get; set; }

    /// <summary>Gets or sets the days ahead of the expiring filter.</summary>
    [FromQuery(Name = "expiring")]
    public string? Expiring { get; set; }

    /// <summary>Gets or sets the expired filter.</summary>
    [FromQuery(Name = "expired")]
    public string? Expired { get; set; }
}
