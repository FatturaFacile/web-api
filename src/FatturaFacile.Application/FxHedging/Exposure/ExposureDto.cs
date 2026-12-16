// <copyright file="ExposureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Exposure;

/// <summary>The monthly net exposure against the active hedges, with the hedge ratio per bucket.</summary>
public sealed record ExposureDto
{
    /// <summary>Gets the day the exposure is computed for.</summary>
    public DateOnly AsOf { get; init; }

    /// <summary>Gets the reporting currency.</summary>
    public string ReportingCurrency { get; init; } = string.Empty;

    /// <summary>Gets the months of the horizon (yyyy-MM).</summary>
    public IReadOnlyList<string> Months { get; init; } = [];

    /// <summary>Gets the exposure per currency.</summary>
    public IReadOnlyDictionary<string, ExposureCurrencyDto> Currencies { get; init; } = new Dictionary<string, ExposureCurrencyDto>(StringComparer.Ordinal);

    /// <summary>Gets the summary in the reporting currency.</summary>
    public required ExposureSummaryDto Summary { get; init; }

    /// <summary>Gets the policy.</summary>
    public required ExposurePolicyDto Policy { get; init; }

    /// <summary>Gets the buckets that are under or over hedged.</summary>
    public IReadOnlyList<ExposureAlertDto> Alerts { get; init; } = [];
}
