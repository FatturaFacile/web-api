// <copyright file="CmmsVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Cmms;

/// <summary>The values of the CMMS module and how they map onto the plant profile of the quality and maintenance module.</summary>
public static class CmmsVocabulary
{
    /// <summary>The running hours per day of an asset that does not declare them.</summary>
    public const decimal DefaultOperatingHoursPerDay = 24m;

    /// <summary>The level of an asset without a plant profile.</summary>
    public const string DefaultLevel = "machine";

    /// <summary>The status of a running asset.</summary>
    public const string Active = "active";

    /// <summary>The status of an asset under repair.</summary>
    public const string InMaintenance = "in_maintenance";

    /// <summary>Operating hours meter.</summary>
    public const string OperatingHoursMeter = "operating_hours";

    /// <summary>Cycles meter.</summary>
    public const string CyclesMeter = "cycles";

    /// <summary>Custom meter.</summary>
    public const string CustomMeter = "custom";

    /// <summary>A reading typed by an operator.</summary>
    public const string ManualSource = "manual";

    /// <summary>A reading sent by an IoT gateway.</summary>
    public const string IotSource = "iot";

    /// <summary>Gets the hierarchy levels, from the top.</summary>
    public static IReadOnlyList<string> Levels { get; } = ["plant", "production_line", "machine", "sub_assembly", "component"];

    /// <summary>Gets the criticality classes.</summary>
    public static IReadOnlyList<string> Criticalities { get; } = ["low", "medium", "high", "critical"];

    /// <summary>Gets the operational statuses.</summary>
    public static IReadOnlyList<string> OperationalStatuses { get; } = [Active, InMaintenance, "standby", "decommissioned"];

    /// <summary>Gets the meter types.</summary>
    public static IReadOnlyList<string> MeterTypes { get; } = [OperatingHoursMeter, CyclesMeter, "kilometers", CustomMeter];

    /// <summary>Gets the reading sources.</summary>
    public static IReadOnlyList<string> Sources { get; } = [ManualSource, IotSource, "mes"];

    /// <summary>Gets the rank of a level: a child has a higher rank than its parent.</summary>
    /// <param name="level">The level.</param>
    /// <returns>The rank, from 1.</returns>
    public static int Rank(string level) => level switch
    {
        "plant" => 1,
        "production_line" => 2,
        "sub_assembly" => 4,
        "component" => 5,
        _ => 3,
    };

    /// <summary>Gets the plant profile node type of a level.</summary>
    /// <param name="level">The level.</param>
    /// <returns>The node type.</returns>
    public static string ToNodeType(string level) => level switch
    {
        "plant" => "site",
        "production_line" => "line",
        _ => level,
    };

    /// <summary>Gets the level of a plant profile node type.</summary>
    /// <param name="nodeType">The node type, or <see langword="null"/> without a profile.</param>
    /// <returns>The level.</returns>
    public static string ToLevel(string? nodeType) => nodeType switch
    {
        null => DefaultLevel,
        "site" => "plant",
        "line" => "production_line",
        _ => nodeType,
    };

    /// <summary>Gets the CMMS status of a plant profile status.</summary>
    /// <param name="plantStatus">The plant status, or <see langword="null"/> without a profile.</param>
    /// <returns>The status.</returns>
    public static string ToStatus(string? plantStatus) => plantStatus switch
    {
        "under_maintenance" or "breakdown" => InMaintenance,
        "standby" => "standby",
        "decommissioned" => "decommissioned",
        _ => Active,
    };

    /// <summary>Gets the plant profile statuses shown as a CMMS status.</summary>
    /// <param name="status">The CMMS status.</param>
    /// <returns>The plant statuses; the first one is written when the status is set.</returns>
    public static IReadOnlyList<string> ToPlantStatuses(string status) => status switch
    {
        Active => ["operational", "degraded"],
        InMaintenance => ["under_maintenance", "breakdown"],
        _ => [status],
    };

    /// <summary>Gets the default unit of a meter type.</summary>
    /// <param name="meterType">The meter type.</param>
    /// <returns>The unit, or <see langword="null"/> for custom meters.</returns>
    public static string? DefaultUnit(string meterType) => meterType switch
    {
        OperatingHoursMeter => "h",
        CyclesMeter => "cycles",
        "kilometers" => "km",
        _ => null,
    };

    /// <summary>Gets the code under which the readings of a meter are stored.</summary>
    /// <param name="meterType">The meter type.</param>
    /// <param name="hoursMeterCode">The hours meter code of the plant profile.</param>
    /// <returns>The meter code.</returns>
    public static string MeterCode(string meterType, string hoursMeterCode) =>
        string.Equals(meterType, OperatingHoursMeter, StringComparison.Ordinal) ? hoursMeterCode : meterType;
}
