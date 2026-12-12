// <copyright file="RmaQueueFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RmaEngine.Queue;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.RmaEngine;

/// <summary>
/// The query string filters of the queue of returns and of its KPI strip.
/// </summary>
public sealed class RmaQueueFilterQuery
{
    /// <summary>Gets or sets the statuses, separated by commas.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }

    /// <summary>Gets or sets the queue stage.</summary>
    [FromQuery(Name = "stage")]
    public string? Stage { get; set; }

    /// <summary>Gets or sets the channel the request came from.</summary>
    [FromQuery(Name = "channel")]
    public string? Channel { get; set; }

    /// <summary>Gets or sets the carrier of the waybill.</summary>
    [FromQuery(Name = "carrier_code")]
    public string? CarrierCode { get; set; }

    /// <summary>Gets or sets the minimum age of a return that is not final, in days.</summary>
    [FromQuery(Name = "aging_days")]
    public string? AgingDays { get; set; }

    /// <summary>Gets or sets the legal entity.</summary>
    [FromQuery(Name = "legal_entity_id")]
    public string? LegalEntityId { get; set; }

    /// <summary>Gets or sets the fiscal regime.</summary>
    [FromQuery(Name = "fiscal_country")]
    public string? FiscalCountry { get; set; }

    /// <summary>Gets or sets the customer.</summary>
    [FromQuery(Name = "customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>Gets or sets the search term over the number, the tracking number and the customer name.</summary>
    [FromQuery(Name = "search")]
    public string? Search { get; set; }

    /// <summary>Gets or sets the first day of the request.</summary>
    [FromQuery(Name = "from")]
    public string? From { get; set; }

    /// <summary>Gets or sets the last day of the request.</summary>
    [FromQuery(Name = "to")]
    public string? To { get; set; }

    /// <summary>Gets or sets the sort: "aging" puts the oldest requests first.</summary>
    [FromQuery(Name = "sort")]
    public string? Sort { get; set; }

    /// <summary>
    /// Builds the filters of the queue.
    /// </summary>
    /// <returns>The filters.</returns>
    public RmaQueueFilter ToFilter() =>
        new(Status, Stage, Channel, CarrierCode, AgingDays, LegalEntityId, FiscalCountry, CustomerId, Search, From, To, string.Equals(Sort, "aging", StringComparison.Ordinal));
}
