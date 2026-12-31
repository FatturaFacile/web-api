// <copyright file="TraceExplorerParameters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Observability;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Observability;

/// <summary>The query string of the trace explorer.</summary>
public sealed record TraceExplorerParameters
{
    /// <summary>Gets the correlation.</summary>
    [FromQuery(Name = "correlation_id")]
    public string? CorrelationId { get; init; }

    /// <summary>Gets the trace.</summary>
    [FromQuery(Name = "trace_id")]
    public string? TraceId { get; init; }

    /// <summary>Gets the company.</summary>
    [FromQuery(Name = "tenant_id")]
    public string? TenantId { get; init; }

    /// <summary>Gets a status code or class.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; init; }

    /// <summary>Gets a part of the route.</summary>
    [FromQuery(Name = "route")]
    public string? Route { get; init; }

    /// <summary>Gets the start.</summary>
    [FromQuery(Name = "from")]
    public string? From { get; init; }

    /// <summary>Gets the end.</summary>
    [FromQuery(Name = "to")]
    public string? To { get; init; }

    /// <summary>Gets the most requests.</summary>
    [FromQuery(Name = "limit")]
    public string? Limit { get; init; }

    /// <summary>The search.</summary>
    /// <returns>The query.</returns>
    public SearchTracesQuery ToQuery() => new()
    {
        CorrelationId = CorrelationId,
        TraceId = TraceId,
        TenantId = TenantId,
        Status = Status,
        Route = Route,
        From = From,
        To = To,
        Limit = Limit,
    };
}
