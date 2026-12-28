// <copyright file="KpiVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The closed value lists of the KPI cockpits.</summary>
public static class KpiVocabulary
{
    /// <summary>The CEO cockpit.</summary>
    public const string Ceo = "ceo";

    /// <summary>The CFO cockpit.</summary>
    public const string Cfo = "cfo";

    /// <summary>The sales cockpit.</summary>
    public const string Sales = "sales";

    /// <summary>The operations cockpit.</summary>
    public const string Operations = "operations";

    /// <summary>The HR cockpit.</summary>
    public const string Hr = "hr";

    /// <summary>A member's own cockpit.</summary>
    public const string Custom = "custom";

    /// <summary>A single figure.</summary>
    public const string MetricCard = "metric_card";

    /// <summary>A waterfall.</summary>
    public const string WaterfallChart = "waterfall_chart";

    /// <summary>A trend.</summary>
    public const string AreaTrend = "area_trend";

    /// <summary>A funnel.</summary>
    public const string Funnel = "funnel";

    /// <summary>A heatmap.</summary>
    public const string Heatmap = "heatmap";

    /// <summary>A top-N table.</summary>
    public const string TopNTable = "top_n_table";

    /// <summary>A gauge.</summary>
    public const string Gauge = "gauge";

    /// <summary>Against the same period of the previous year.</summary>
    public const string Yoy = "yoy";

    /// <summary>Against the previous month.</summary>
    public const string Mom = "mom";

    /// <summary>Against the previous year to date.</summary>
    public const string Ytd = "ytd";

    /// <summary>Against the budget.</summary>
    public const string Budget = "budget";

    /// <summary>A breach of the warning boundary.</summary>
    public const string Warning = "warning";

    /// <summary>A breach of the critical boundary.</summary>
    public const string Critical = "critical";

    /// <summary>A new alert.</summary>
    public const string Open = "open";

    /// <summary>A handled alert.</summary>
    public const string Acknowledged = "acknowledged";

    /// <summary>The in-application channel.</summary>
    public const string InApp = "in_app";

    /// <summary>The push channel.</summary>
    public const string Push = "push";

    /// <summary>The e-mail channel.</summary>
    public const string Email = "email";

    /// <summary>Gets the roles of the cockpits.</summary>
    public static IReadOnlyList<string> Roles { get; } = [Ceo, Cfo, Sales, Operations, Hr, Custom];

    /// <summary>Gets the visualisations.</summary>
    public static IReadOnlyList<string> WidgetTypes { get; } = [MetricCard, WaterfallChart, AreaTrend, Funnel, Heatmap, TopNTable, Gauge];

    /// <summary>Gets the comparisons.</summary>
    public static IReadOnlyList<string> Comparisons { get; } = [Yoy, Mom, Ytd, Budget];

    /// <summary>Gets the period presets.</summary>
    public static IReadOnlyList<string> Presets { get; } = ["mtd", "qtd", "ytd", "last_12m", "custom"];

    /// <summary>Gets the display currencies.</summary>
    public static IReadOnlyList<string> Currencies { get; } = ["CHF", "EUR"];

    /// <summary>Gets the threshold operators.</summary>
    public static IReadOnlyList<string> Operators { get; } = ["<", "<=", ">", ">="];

    /// <summary>Gets the notification channels.</summary>
    public static IReadOnlyList<string> Channels { get; } = [InApp, Push, Email];

    /// <summary>Gets the aging buckets.</summary>
    public static IReadOnlyList<string> Buckets { get; } = ["current", "1_30", "31_60", "61_90", "over_90"];
}
