// <copyright file="MaintenancePlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>A preventive maintenance plan; amounts are decimal strings.</summary>
public sealed record MaintenancePlanDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the asset.</summary>
    public Guid? AssetId { get; init; }

    /// <summary>Gets the asset class.</summary>
    public Guid? AssetClassId { get; init; }

    /// <summary>Gets the code.</summary>
    public string PlanCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the maintenance type.</summary>
    public string MaintenanceType { get; init; } = string.Empty;

    /// <summary>Gets the trigger.</summary>
    public string TriggerType { get; init; } = string.Empty;

    /// <summary>Gets the days between executions.</summary>
    public int? FrequencyDays { get; init; }

    /// <summary>Gets the meter.</summary>
    public string? MeterCode { get; init; }

    /// <summary>Gets the meter units between executions.</summary>
    public string? MeterIntervalUnits { get; init; }

    /// <summary>Gets the reading the next due meter counts from.</summary>
    public string? LastMeterReading { get; init; }

    /// <summary>Gets the reading at which the plan is due.</summary>
    public string? NextDueMeter { get; init; }

    /// <summary>Gets the lead time in days.</summary>
    public int? LeadTimeDays { get; init; }

    /// <summary>Gets the estimated duration in hours.</summary>
    public string? EstimatedDurationHours { get; init; }

    /// <summary>Gets the estimated cost.</summary>
    public string? EstimatedCost { get; init; }

    /// <summary>Gets the date of the last execution.</summary>
    public DateOnly? LastExecutedDate { get; init; }

    /// <summary>Gets the date of the next execution.</summary>
    public DateOnly? NextDueDate { get; init; }

    /// <summary>Gets a value indicating whether the plan is active.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the checklist.</summary>
    public JsonElement? Checklist { get; init; }
}
