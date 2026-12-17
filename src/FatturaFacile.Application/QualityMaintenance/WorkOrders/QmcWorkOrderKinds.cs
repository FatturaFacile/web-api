// <copyright file="QmcWorkOrderKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Maps the kinds of work of the technicians to the maintenance types of the asset module.</summary>
public static class QmcWorkOrderKinds
{
    /// <summary>Gets the kinds of work.</summary>
    public static IReadOnlyList<string> All { get; } = ["preventive", "predictive", "corrective", "breakdown", "calibration", "safety_compliance"];

    /// <summary>Gets the effective statuses, in board order.</summary>
    public static IReadOnlyList<string> Statuses { get; } = ["draft", "scheduled", "in_progress", "waiting_parts", "completed", "verified", "cancelled"];

    /// <summary>Gets the maintenance type of a kind.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The type.</returns>
    public static string TypeOf(string kind) => kind switch
    {
        "breakdown" => "emergency",
        "safety_compliance" => "preventive",
        _ => kind,
    };

    /// <summary>Gets the kind of a maintenance type.</summary>
    /// <param name="maintenanceType">The type.</param>
    /// <returns>The kind.</returns>
    public static string OfType(string maintenanceType) => maintenanceType switch
    {
        "predictive" or "condition_based" => "predictive",
        "corrective" => "corrective",
        "emergency" => "breakdown",
        "calibration" => "calibration",
        _ => "preventive",
    };

    /// <summary>Gets the maintenance types read as a kind.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The types.</returns>
    public static IReadOnlyList<string> TypesOf(string kind) =>
        [.. new[] { "preventive", "upgrade", "predictive", "condition_based", "corrective", "emergency", "calibration" }.Where(x => string.Equals(OfType(x), kind, StringComparison.Ordinal))];
}
