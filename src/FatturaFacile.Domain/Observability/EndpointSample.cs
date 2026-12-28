// <copyright file="EndpointSample.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Observability;

/// <summary>A timed API request (table "observability_endpoint_samples"). Platform diagnostics: not filtered by tenant.</summary>
public sealed class EndpointSample : IEntity
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Gets or sets the company of the request, if any.</summary>
    public Guid? TenantId { get; set; }

    /// <summary>Gets or sets the HTTP method.</summary>
    public string Method { get; set; } = string.Empty;

    /// <summary>Gets or sets the route template.</summary>
    public string Route { get; set; } = string.Empty;

    /// <summary>Gets or sets the response status.</summary>
    public int StatusCode { get; set; }

    /// <summary>Gets or sets the duration in milliseconds.</summary>
    public double DurationMs { get; set; }

    /// <summary>Gets or sets the number of database commands.</summary>
    public int DbQueryCount { get; set; }

    /// <summary>Gets or sets the time spent in the database, in milliseconds.</summary>
    public double DbTimeMs { get; set; }

    /// <summary>Gets or sets the trace identifier.</summary>
    public string? TraceId { get; set; }

    /// <summary>Gets or sets the correlation identifier.</summary>
    public string? CorrelationId { get; set; }

    /// <summary>Gets or sets the capture instant (UTC).</summary>
    public DateTime CapturedAt { get; set; }

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }
}
