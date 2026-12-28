// <copyright file="TracedLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>A recorded technical error of the found traces.</summary>
public sealed record TracedLogDto
{
    /// <summary>Gets the instant (UTC).</summary>
    public DateTime Timestamp { get; init; }

    /// <summary>Gets the severity in lower case.</summary>
    public string Level { get; init; } = string.Empty;

    /// <summary>Gets the redacted message.</summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>Gets the trace.</summary>
    public string? TraceId { get; init; }

    /// <summary>Gets the span.</summary>
    public string? SpanId { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the route.</summary>
    public string? Route { get; init; }
}
