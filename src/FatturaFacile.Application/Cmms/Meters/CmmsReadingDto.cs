// <copyright file="CmmsReadingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Meters;

/// <summary>A meter reading.</summary>
public sealed record CmmsReadingDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the cumulative value.</summary>
    public decimal ReadingValue { get; init; }

    /// <summary>Gets the increase over the previous reading.</summary>
    public decimal Delta { get; init; }

    /// <summary>Gets the source.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the reading time.</summary>
    public DateTime RecordedAt { get; init; }

    /// <summary>Gets the user who recorded it.</summary>
    public Guid? RecordedBy { get; init; }

    /// <summary>Gets the reference of the sender.</summary>
    public string? ExternalRef { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
