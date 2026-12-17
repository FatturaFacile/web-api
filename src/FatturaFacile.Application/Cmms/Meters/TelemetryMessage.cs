// <copyright file="TelemetryMessage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Meters;

/// <summary>A meter reading as sent by an operator, a gateway or a MES.</summary>
public sealed record TelemetryMessage
{
    /// <summary>Gets the asset identifier.</summary>
    public Guid? AssetId { get; init; }

    /// <summary>Gets the asset code.</summary>
    public string? AssetCode { get; init; }

    /// <summary>Gets the asset barcode.</summary>
    public string? Barcode { get; init; }

    /// <summary>Gets the cumulative value.</summary>
    public decimal? ReadingValue { get; init; }

    /// <summary>Gets the reading time.</summary>
    public DateTime? RecordedAt { get; init; }

    /// <summary>Gets the source.</summary>
    public string? Source { get; init; }

    /// <summary>Gets the reference of the sender.</summary>
    public string? ExternalRef { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
