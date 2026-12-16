// <copyright file="ExposureCurrencyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Exposure;

/// <summary>The exposure of one currency over the months of the horizon.</summary>
public sealed record ExposureCurrencyDto
{
    /// <summary>Gets a value indicating whether the currency is the reporting currency.</summary>
    public bool IsReporting { get; init; }

    /// <summary>Gets the rate that converts one unit into the reporting currency, or <see langword="null"/> when no rate is stored.</summary>
    public decimal? ToReportingRate { get; init; }

    /// <summary>Gets the month by month rows.</summary>
    public IReadOnlyList<ExposureRowDto> Rows { get; init; } = [];

    /// <summary>Gets the totals over the horizon.</summary>
    public required ExposureRowDto Totals { get; init; }
}
