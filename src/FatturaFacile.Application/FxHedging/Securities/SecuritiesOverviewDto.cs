// <copyright file="SecuritiesOverviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>The KPIs of the portfolio: per currency, per asset class and in the reporting currency.</summary>
public record SecuritiesOverviewDto
{
    /// <summary>Gets the day of the valuation.</summary>
    public DateOnly AsOf { get; init; }

    /// <summary>Gets the reporting currency.</summary>
    public string ReportingCurrency { get; init; } = string.Empty;

    /// <summary>Gets the number of open positions.</summary>
    public int Positions { get; init; }

    /// <summary>Gets the totals in the reporting currency.</summary>
    public OverviewTotalsDto Totals { get; init; } = new();

    /// <summary>Gets the KPIs per currency, in the currency of the positions.</summary>
    public IReadOnlyDictionary<string, OverviewBucketDto> ByCurrency { get; init; } = new Dictionary<string, OverviewBucketDto>(StringComparer.Ordinal);

    /// <summary>Gets the KPIs per asset class, in the reporting currency.</summary>
    public IReadOnlyDictionary<string, OverviewBucketDto> ByAssetClass { get; init; } = new Dictionary<string, OverviewBucketDto>(StringComparer.Ordinal);

    /// <summary>Gets the currencies without a rate: their positions are listed per currency and left out of the reporting totals.</summary>
    public IReadOnlyList<string> CurrenciesWithoutRate { get; init; } = [];
}
