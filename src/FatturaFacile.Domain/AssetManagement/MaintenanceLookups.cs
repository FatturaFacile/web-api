// <copyright file="MaintenanceLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>The accepted values of the maintenance forms.</summary>
public static class MaintenanceLookups
{
    /// <summary>Gets the maintenance types of a plan.</summary>
    public static IReadOnlyList<string> PlanTypes { get; } = ["preventive", "condition_based", "predictive", "calibration"];

    /// <summary>Gets the triggers of a plan.</summary>
    public static IReadOnlyList<string> TriggerTypes { get; } = ["time", "meter", "time_or_meter"];

    /// <summary>Gets the maintenance types of a work order.</summary>
    public static IReadOnlyList<string> WorkOrderTypes { get; } = ["preventive", "corrective", "condition_based", "emergency", "upgrade"];

    /// <summary>Gets the priorities of a work order.</summary>
    public static IReadOnlyList<string> Priorities { get; } = ["low", "medium", "high", "critical"];

    /// <summary>Gets the maintenance types that repair a failure (and stop the asset when the order is opened).</summary>
    public static IReadOnlyList<string> FailureTypes { get; } = ["corrective", "emergency"];
}
