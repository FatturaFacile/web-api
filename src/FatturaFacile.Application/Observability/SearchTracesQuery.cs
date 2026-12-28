// <copyright file="SearchTracesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Searches requests, statements and errors; every filter is optional and received as text.</summary>
public sealed record SearchTracesQuery : IRequest<TraceExplorerDto>
{
    /// <summary>Gets the correlation identifier.</summary>
    public string? CorrelationId { get; init; }

    /// <summary>Gets the trace identifier, 32 hexadecimal digits.</summary>
    public string? TraceId { get; init; }

    /// <summary>Gets the company.</summary>
    public string? TenantId { get; init; }

    /// <summary>Gets a status code or class such as "5xx".</summary>
    public string? Status { get; init; }

    /// <summary>Gets a part of the route.</summary>
    public string? Route { get; init; }

    /// <summary>Gets the start of the time frame.</summary>
    public string? From { get; init; }

    /// <summary>Gets the end of the time frame.</summary>
    public string? To { get; init; }

    /// <summary>Gets the most requests, 50 by default.</summary>
    public string? Limit { get; init; }
}
