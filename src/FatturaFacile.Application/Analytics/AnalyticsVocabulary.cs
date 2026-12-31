// <copyright file="AnalyticsVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>The keys and values of the KPI layer.</summary>
public static class AnalyticsVocabulary
{
    /// <summary>No comparison.</summary>
    public const string CompareNone = "none";

    /// <summary>The period of the same length right before.</summary>
    public const string ComparePreviousPeriod = "previous_period";

    /// <summary>The same dates one year earlier.</summary>
    public const string ComparePreviousYear = "previous_year";

    /// <summary>Calculated on request.</summary>
    public const string SourceLive = "live";

    /// <summary>Read from the daily snapshots.</summary>
    public const string SourceSnapshot = "snapshot";

    /// <summary>A period of fixed dates.</summary>
    public const string PresetCustom = "custom";

    /// <summary>Money.</summary>
    public const string UnitCurrency = "currency";

    /// <summary>A number of things.</summary>
    public const string UnitCount = "count";

    /// <summary>An indicator that covers the dates of the report and can be compared.</summary>
    public const string KindPeriod = "period";

    /// <summary>An indicator that describes today and cannot be rebuilt for a past date.</summary>
    public const string KindSnapshot = "snapshot";

    /// <summary>Net sales.</summary>
    public const string Sales = "sales";

    /// <summary>Net purchases.</summary>
    public const string Purchases = "purchases";

    /// <summary>Gross margin.</summary>
    public const string Margin = "margin";

    /// <summary>Receivables aging.</summary>
    public const string ReceivablesAging = "receivables-aging";

    /// <summary>Payables aging.</summary>
    public const string PayablesAging = "payables-aging";

    /// <summary>Stock value.</summary>
    public const string StockValue = "stock-value";

    /// <summary>Project margin.</summary>
    public const string ProjectMargin = "project-margin";

    /// <summary>Headcount.</summary>
    public const string Headcount = "hr-headcount";

    /// <summary>Gets every indicator, in the order of the reports.</summary>
    public static IReadOnlyList<string> Kpis { get; } =
        [Sales, Purchases, Margin, ReceivablesAging, PayablesAging, StockValue, ProjectMargin, Headcount];

    /// <summary>Gets the indicators stored every night.</summary>
    public static IReadOnlyList<string> SnapshotKpis { get; } =
        [Sales, Purchases, Margin, ReceivablesAging, PayablesAging, StockValue];

    /// <summary>Gets the comparisons.</summary>
    public static IReadOnlyList<string> Comparisons { get; } = [CompareNone, ComparePreviousPeriod, ComparePreviousYear];

    /// <summary>Gets the sources.</summary>
    public static IReadOnlyList<string> Sources { get; } = [SourceLive, SourceSnapshot];

    /// <summary>Gets the period presets of saved reports.</summary>
    public static IReadOnlyList<string> Presets { get; } =
        [PresetCustom, "month_to_date", "last_month", "quarter_to_date", "year_to_date", "last_30_days"];
}
