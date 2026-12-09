// <copyright file="GetInsightsDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiCognitive.Insights;

/// <summary>
/// Reads the Predictive Insights and Anomaly Center (Laravel "AiInsightController@dashboard"). The filters of the shared "AiListRequest"
/// are validated but the dashboard only uses the horizon.
/// </summary>
/// <param name="HorizonDays">The days of the cash flow projection, from 1 to 400 (raw query value).</param>
/// <param name="Status">The status filter of the shared list request (raw query value).</param>
/// <param name="Kind">The kind filter of the shared list request (raw query value).</param>
/// <param name="Priority">The priority filter of the shared list request (raw query value).</param>
public sealed record GetInsightsDashboardQuery(string? HorizonDays, string? Status, string? Kind, string? Priority) : IQuery<InsightsDashboardDto>
{
    /// <summary>The fewest days of the projection.</summary>
    public const int MinHorizonDays = 1;

    /// <summary>The most days of the projection.</summary>
    public const int MaxHorizonDays = 400;

    /// <summary>Reads the horizon.</summary>
    /// <param name="text">The raw query value.</param>
    /// <param name="days">The days.</param>
    /// <returns><see langword="true"/> when the text is a whole number from 1 to 400.</returns>
    public static bool TryParseHorizon(string? text, out int days) =>
        int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out days)
        && days is >= MinHorizonDays and <= MaxHorizonDays;
}
