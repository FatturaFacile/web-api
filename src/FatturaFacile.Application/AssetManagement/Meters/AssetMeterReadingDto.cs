// <copyright file="AssetMeterReadingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Meters;

/// <summary>A meter reading of an asset (Laravel "AssetMeterReadingResource").</summary>
public sealed record AssetMeterReadingDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the meter.</summary>
    public string MeterCode { get; init; } = string.Empty;

    /// <summary>Gets the cumulative reading, with two decimals.</summary>
    public string? ReadingValue { get; init; }

    /// <summary>Gets when the meter was read.</summary>
    public DateTime ReadAt { get; init; }

    /// <summary>Gets where the reading comes from.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the user who recorded the reading.</summary>
    public Guid? RecordedByUserId { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
