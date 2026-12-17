// <copyright file="QmcPlanFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>The fields of a maintenance plan.</summary>
public abstract record QmcPlanFields
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the code (creation only).</summary>
    public Optional<string?> PlanCode { get; init; }

    /// <summary>Gets the asset (creation only).</summary>
    public Optional<Guid?> AssetId { get; init; }

    /// <summary>Gets the maintenance type.</summary>
    public Optional<string?> MaintenanceType { get; init; }

    /// <summary>Gets the strategy.</summary>
    public Optional<string?> Strategy { get; init; }

    /// <summary>Gets the trigger.</summary>
    public Optional<string?> TriggerType { get; init; }

    /// <summary>Gets the meter.</summary>
    public Optional<string?> MeterCode { get; init; }

    /// <summary>Gets the meter interval.</summary>
    public Optional<decimal?> MeterIntervalUnits { get; init; }

    /// <summary>Gets the calendar unit.</summary>
    public Optional<string?> RecurrenceUnit { get; init; }

    /// <summary>Gets the number of units.</summary>
    public Optional<int?> RecurrenceInterval { get; init; }

    /// <summary>Gets the lead time in days.</summary>
    public Optional<int?> LeadTimeDays { get; init; }

    /// <summary>Gets the estimated duration.</summary>
    public Optional<decimal?> EstimatedDurationHours { get; init; }

    /// <summary>Gets the estimated cost.</summary>
    public Optional<decimal?> EstimatedCost { get; init; }

    /// <summary>Gets the next due date.</summary>
    public Optional<DateOnly?> NextDueDate { get; init; }

    /// <summary>Gets the activity.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the safety instructions.</summary>
    public Optional<string?> SafetyInstructions { get; init; }

    /// <summary>Gets a value indicating whether lockout/tagout is needed.</summary>
    public Optional<bool?> LotoRequired { get; init; }

    /// <summary>Gets the required skills.</summary>
    public Optional<IReadOnlyList<string>?> RequiredSkills { get; init; }

    /// <summary>Gets the checklist.</summary>
    public Optional<IReadOnlyList<QmcChecklistInput>?> Checklist { get; init; }
}
