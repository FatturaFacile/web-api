// <copyright file="HrAnalyticsFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The query string the workforce analytics read; each analysis uses the values it needs and all of them are validated.</summary>
/// <param name="From">The first day of the range.</param>
/// <param name="To">The last day of the range; today when it is null.</param>
/// <param name="AsOf">The day the figures are taken on; today when it is null.</param>
/// <param name="Granularity">The size of the periods: month, quarter or year.</param>
/// <param name="Days">The days of the window of expiries.</param>
public sealed record HrAnalyticsFilter(DateOnly? From, DateOnly? To, DateOnly? AsOf, string? Granularity, int? Days)
{
    /// <summary>The most days of the window of expiries.</summary>
    public const int MaximumDays = 365;
}
