// <copyright file="ConnectorCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>One probe of a connector.</summary>
public sealed record ConnectorCheckDto
{
    /// <summary>Gets the instant.</summary>
    public DateTime CheckedAt { get; init; }

    /// <summary>Gets "operational" or "outage".</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the latency in milliseconds.</summary>
    public int? LatencyMs { get; init; }

    /// <summary>Gets the HTTP status.</summary>
    public int? HttpStatus { get; init; }

    /// <summary>Gets the failure.</summary>
    public string? Error { get; init; }
}
