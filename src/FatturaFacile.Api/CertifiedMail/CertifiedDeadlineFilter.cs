// <copyright file="CertifiedDeadlineFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.CertifiedMail;

/// <summary>
/// Query string of the deadline list.
/// </summary>
public sealed class CertifiedDeadlineFilter
{
    /// <summary>Gets the filter: traffic light.</summary>
    [FromQuery(Name = "urgency_level")]
    public string? UrgencyLevel { get; init; }

    /// <summary>Gets the filter: status.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; init; }

    /// <summary>Gets the filter: message.</summary>
    [FromQuery(Name = "message_id")]
    public string? MessageId { get; init; }

    /// <summary>Gets the filter: first due day.</summary>
    [FromQuery(Name = "due_from")]
    public string? DueFrom { get; init; }

    /// <summary>Gets the filter: last due day.</summary>
    [FromQuery(Name = "due_to")]
    public string? DueTo { get; init; }

    /// <summary>Gets the filter: the page, from 1.</summary>
    [FromQuery(Name = "page")]
    public string? Page { get; init; }

    /// <summary>Gets the filter: the page size, at most 100.</summary>
    [FromQuery(Name = "per_page")]
    public string? PerPage { get; init; }
}
