// <copyright file="QmcPlantVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.QualityMaintenance;

/// <summary>The codes of the plant maintenance side of the module.</summary>
public static class QmcPlantVocabulary
{
    /// <summary>The meter code of the cycle count.</summary>
    public const string CyclesMeterCode = "cycles";

    /// <summary>The criticality of an asset without profile.</summary>
    public const string DefaultCriticality = "medium";

    /// <summary>The operational status of an asset without profile.</summary>
    public const string DefaultOperationalStatus = "operational";

    /// <summary>The node type of an asset without profile.</summary>
    public const string DefaultNodeType = "machine";

    /// <summary>The preventive strategy.</summary>
    public const string Preventive = "preventive";

    /// <summary>The predictive strategy.</summary>
    public const string Predictive = "predictive";

    /// <summary>The calibration kind.</summary>
    public const string Calibration = "calibration";

    /// <summary>The custom recurrence unit, counted in days.</summary>
    public const string CustomUnit = "custom";

    /// <summary>Gets the criticalities.</summary>
    public static IReadOnlyList<string> Criticalities { get; } = ["low", "medium", "high", "critical"];

    /// <summary>Gets the operational statuses.</summary>
    public static IReadOnlyList<string> OperationalStatuses { get; } = ["operational", "degraded", "under_maintenance", "breakdown", "decommissioned"];

    /// <summary>Gets the node types.</summary>
    public static IReadOnlyList<string> NodeTypes { get; } = ["site", "line", "machine", "sub_assembly"];

    /// <summary>Gets the recurrence units.</summary>
    public static IReadOnlyList<string> RecurrenceUnits { get; } = ["daily", "weekly", "monthly", "quarterly", "yearly", CustomUnit];

    /// <summary>Gets the strategies.</summary>
    public static IReadOnlyList<string> Strategies { get; } = [Preventive, Predictive];

    /// <summary>Gets the days of one recurrence unit.</summary>
    /// <param name="unit">The unit.</param>
    /// <returns>The days.</returns>
    public static int UnitDays(string unit) => unit switch
    {
        "weekly" => 7,
        "monthly" => 30,
        "quarterly" => 90,
        "yearly" => 365,
        _ => 1,
    };
}
