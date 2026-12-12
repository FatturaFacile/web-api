// <copyright file="RmaEngineSourceFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RmaEngine.Eligibility;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.RmaEngine;

/// <summary>
/// The query string filters of the original sales a return can refer to.
/// </summary>
public sealed class RmaEngineSourceFilterQuery
{
    /// <summary>Gets or sets the customer.</summary>
    [FromQuery(Name = "customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>Gets or sets the kind of source.</summary>
    [FromQuery(Name = "type")]
    public string? Type { get; set; }

    /// <summary>Gets or sets a part of the document number.</summary>
    [FromQuery(Name = "search")]
    public string? Search { get; set; }

    /// <summary>Gets or sets the legal entity whose policy applies.</summary>
    [FromQuery(Name = "legal_entity_id")]
    public string? LegalEntityId { get; set; }

    /// <summary>
    /// Builds the query.
    /// </summary>
    /// <returns>The query.</returns>
    public ListRmaSourcesQuery ToQuery() => new(CustomerId, Type, Search, LegalEntityId);
}
