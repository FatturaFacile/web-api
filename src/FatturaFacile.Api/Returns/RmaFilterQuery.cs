// <copyright file="RmaFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Returns;

/// <summary>
/// The query-string filters of the return authorisation list.
/// </summary>
public sealed class RmaFilterQuery
{
    /// <summary>Gets or sets the status.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }

    /// <summary>Gets or sets the customer.</summary>
    [FromQuery(Name = "contact_id")]
    public string? ContactId { get; set; }

    /// <summary>Gets or sets the reason code.</summary>
    [FromQuery(Name = "reason_code")]
    public string? ReasonCode { get; set; }

    /// <summary>Gets or sets the part of the return number.</summary>
    [FromQuery(Name = "search")]
    public string? Search { get; set; }

    /// <summary>Gets or sets the first day of the request, "yyyy-MM-dd".</summary>
    [FromQuery(Name = "from")]
    public string? From { get; set; }

    /// <summary>Gets or sets the last day of the request, "yyyy-MM-dd".</summary>
    [FromQuery(Name = "to")]
    public string? To { get; set; }
}
