// <copyright file="QmcMaintenancePlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>A maintenance plan with its quality and maintenance data.</summary>
public sealed record QmcMaintenancePlanDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string PlanCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the asset identifier.</summary>
    public Guid? AssetId { get; init; }

    /// <summary>Gets the asset number.</summary>
    public string? AssetCode { get; init; }

    /// <summary>Gets the asset name.</summary>
    public string? AssetName { get; init; }

    /// <summary>Gets the maintenance type.</summary>
    public string MaintenanceType { get; init; } = string.Empty;

    /// <summary>Gets the strategy.</summary>
    public string Strategy { get; init; } = string.Empty;

    /// <summary>Gets the trigger.</summary>
    public string TriggerType { get; init; } = string.Empty;

    /// <summary>Gets the calendar unit.</summary>
    public string RecurrenceUnit { get; init; } = string.Empty;

    /// <summary>Gets the number of units.</summary>
    public int RecurrenceInterval { get; init; }

    /// <summary>Gets the frequency in days.</summary>
    public int FrequencyDays { get; init; }

    /// <summary>Gets the lead time.</summary>
    public int LeadTimeDays { get; init; }

    /// <summary>Gets the meter.</summary>
    public string? MeterCode { get; init; }

    /// <summary>Gets the meter interval.</summary>
    public string? MeterIntervalUnits { get; init; }

    /// <summary>Gets the meter at the last execution.</summary>
    public string? LastMeterReading { get; init; }

    /// <summary>Gets the meter of the next execution.</summary>
    public string? NextDueMeter { get; init; }

    /// <summary>Gets the latest meter reading.</summary>
    public string? CurrentMeter { get; init; }

    /// <summary>Gets the last execution.</summary>
    public DateOnly? LastExecutedDate { get; init; }

    /// <summary>Gets the next due date.</summary>
    public DateOnly? NextDueDate { get; init; }

    /// <summary>Gets the days left.</summary>
    public int? DaysToDue { get; init; }

    /// <summary>Gets a value indicating whether it is due.</summary>
    public bool IsDue { get; init; }

    /// <summary>Gets why it is due.</summary>
    public string? DueReason { get; init; }

    /// <summary>Gets a value indicating whether a work order is open.</summary>
    public bool HasOpenWorkOrder { get; init; }

    /// <summary>Gets the estimated duration.</summary>
    public string? EstimatedDurationHours { get; init; }

    /// <summary>Gets the estimated cost.</summary>
    public string? EstimatedCost { get; init; }

    /// <summary>Gets a value indicating whether it is active.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the checklist.</summary>
    public IReadOnlyList<QmcChecklistItem> Checklist { get; init; } = [];

    /// <summary>Gets the safety instructions.</summary>
    public string? SafetyInstructions { get; init; }

    /// <summary>Gets a value indicating whether lockout/tagout is needed.</summary>
    public bool LotoRequired { get; init; }

    /// <summary>Gets the required skills.</summary>
    public IReadOnlyList<string> RequiredSkills { get; init; } = [];
}
