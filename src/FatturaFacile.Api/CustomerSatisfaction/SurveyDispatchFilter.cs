// <copyright file="SurveyDispatchFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.CustomerSatisfaction;

/// <summary>
/// Query string of the dispatch monitor.
/// </summary>
public sealed class SurveyDispatchFilter
{
    /// <summary>Gets the status filter.</summary>
    [FromQuery(Name = "dispatch_status")]
    public string? Status { get; init; }

    /// <summary>Gets the event filter.</summary>
    [FromQuery(Name = "trigger_event")]
    public string? TriggerEvent { get; init; }

    /// <summary>Gets the customer filter.</summary>
    [FromQuery(Name = "customer_id")]
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the instrument filter.</summary>
    [FromQuery(Name = "survey_type")]
    public string? SurveyType { get; init; }

    /// <summary>Gets the first day.</summary>
    [FromQuery(Name = "from")]
    public DateOnly? From { get; init; }

    /// <summary>Gets the last day.</summary>
    [FromQuery(Name = "to")]
    public DateOnly? To { get; init; }

    /// <summary>Gets the page.</summary>
    [FromQuery(Name = "page")]
    public string? Page { get; init; }

    /// <summary>Gets the page size.</summary>
    [FromQuery(Name = "per_page")]
    public string? PerPage { get; init; }
}
