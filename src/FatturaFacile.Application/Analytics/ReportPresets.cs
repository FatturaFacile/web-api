// <copyright file="ReportPresets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Analytics;

namespace FatturaFacile.Application.Analytics;

/// <summary>The dates a saved report covers on a given day.</summary>
public static class ReportPresets
{
    /// <summary>Resolves the period.</summary>
    /// <param name="definition">The saved report.</param>
    /// <param name="today">The date of the company.</param>
    /// <returns>The period.</returns>
    public static ReportPeriod Period(ReportDefinition definition, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(definition);
        var month = ReportPeriod.StartOfMonth(today);
        var (from, to) = definition.PeriodPreset switch
        {
            "last_month" => (month.AddMonths(-1), month.AddDays(-1)),
            "quarter_to_date" => (new DateOnly(today.Year, ((today.Month - 1) / 3 * 3) + 1, 1), today),
            "year_to_date" => (new DateOnly(today.Year, 1, 1), today),
            "last_30_days" => (today.AddDays(-29), today),
            AnalyticsVocabulary.PresetCustom => (definition.FromDate ?? month, definition.ToDate ?? today),
            _ => (month, today),
        };
        return ReportPeriod.Create(from, to, definition.Compare, "period");
    }
}
