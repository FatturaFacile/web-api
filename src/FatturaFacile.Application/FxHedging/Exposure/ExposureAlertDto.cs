// <copyright file="ExposureAlertDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Exposure;

/// <summary>A bucket that is under or over hedged against the policy.</summary>
public sealed record ExposureAlertDto
{
    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the month.</summary>
    public string Month { get; init; } = string.Empty;

    /// <summary>Gets the status: under_hedged or over_hedged.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the hedge ratio in percent.</summary>
    public decimal? HedgeRatio { get; init; }

    /// <summary>Gets the net exposure.</summary>
    public decimal NetExposure { get; init; }

    /// <summary>Gets the exposure left after the hedges.</summary>
    public decimal UncoveredExposure { get; init; }
}
