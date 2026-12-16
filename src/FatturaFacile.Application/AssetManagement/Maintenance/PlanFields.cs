// <copyright file="PlanFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>The fields of a maintenance plan form.</summary>
public abstract record PlanFields
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> PlanCode { get; init; }

    /// <summary>Gets the asset.</summary>
    public Optional<Guid?> AssetId { get; init; }

    /// <summary>Gets the asset class.</summary>
    public Optional<Guid?> AssetClassId { get; init; }

    /// <summary>Gets the maintenance type.</summary>
    public Optional<string?> MaintenanceType { get; init; }

    /// <summary>Gets the trigger.</summary>
    public Optional<string?> TriggerType { get; init; }

    /// <summary>Gets the days between executions.</summary>
    public Optional<int?> FrequencyDays { get; init; }

    /// <summary>Gets the meter.</summary>
    public Optional<string?> MeterCode { get; init; }

    /// <summary>Gets the meter units between executions.</summary>
    public Optional<decimal?> MeterIntervalUnits { get; init; }

    /// <summary>Gets the lead time in days.</summary>
    public Optional<int?> LeadTimeDays { get; init; }

    /// <summary>Gets the estimated duration in hours.</summary>
    public Optional<decimal?> EstimatedDurationHours { get; init; }

    /// <summary>Gets the estimated cost.</summary>
    public Optional<decimal?> EstimatedCost { get; init; }

    /// <summary>Gets the date of the next execution.</summary>
    public Optional<DateOnly?> NextDueDate { get; init; }

    /// <summary>Gets a value indicating whether the plan is active (changes only).</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the checklist.</summary>
    public Optional<IReadOnlyList<string>?> Checklist { get; init; }
}
