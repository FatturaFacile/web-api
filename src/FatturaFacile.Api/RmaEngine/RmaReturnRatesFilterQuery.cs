// <copyright file="RmaReturnRatesFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RmaEngine.Analytics;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.RmaEngine;

/// <summary>
/// The filters of the return rate analytics, read as text so the validator can refuse a bad value with a field error.
/// </summary>
public sealed class RmaReturnRatesFilterQuery
{
    /// <summary>Gets or sets the first day (Y-m-d).</summary>
    [FromQuery(Name = "from")]
    public string? From { get; set; }

    /// <summary>Gets or sets the last day (Y-m-d).</summary>
    [FromQuery(Name = "to")]
    public string? To { get; set; }

    /// <summary>Gets or sets the legal entity.</summary>
    [FromQuery(Name = "legal_entity_id")]
    public string? LegalEntityId { get; set; }

    /// <summary>Gets or sets the return channel.</summary>
    [FromQuery(Name = "channel")]
    public string? Channel { get; set; }

    /// <summary>Gets or sets the supplier of the goods.</summary>
    [FromQuery(Name = "supplier_id")]
    public string? SupplierId { get; set; }

    /// <summary>Gets or sets the product.</summary>
    [FromQuery(Name = "product_id")]
    public string? ProductId { get; set; }

    /// <summary>
    /// Builds the query.
    /// </summary>
    /// <returns>The query.</returns>
    public GetRmaReturnRatesQuery ToQuery() => new(From, To, LegalEntityId, Channel, SupplierId, ProductId);
}
