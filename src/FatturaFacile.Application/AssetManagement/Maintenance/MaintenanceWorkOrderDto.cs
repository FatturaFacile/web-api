// <copyright file="MaintenanceWorkOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>A maintenance work order; amounts are decimal strings.</summary>
public record MaintenanceWorkOrderDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string WorkOrderNumber { get; init; } = string.Empty;

    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the plan.</summary>
    public Guid? PlanId { get; init; }

    /// <summary>Gets the maintenance type.</summary>
    public string MaintenanceType { get; init; } = string.Empty;

    /// <summary>Gets the priority.</summary>
    public string Priority { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the approval status.</summary>
    public string ApprovalStatus { get; init; } = string.Empty;

    /// <summary>Gets the planned date.</summary>
    public DateOnly ScheduledDate { get; init; }

    /// <summary>Gets when the work started.</summary>
    public DateTime? StartedAt { get; init; }

    /// <summary>Gets when the work was completed.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets when the order was cancelled.</summary>
    public DateTime? CancelledAt { get; init; }

    /// <summary>Gets when the asset stopped.</summary>
    public DateTime? DowntimeStartedAt { get; init; }

    /// <summary>Gets when the asset restarted.</summary>
    public DateTime? DowntimeEndedAt { get; init; }

    /// <summary>Gets the hours of downtime.</summary>
    public string? DowntimeHours { get; init; }

    /// <summary>Gets the estimated cost.</summary>
    public string? EstimatedCost { get; init; }

    /// <summary>Gets the labour cost.</summary>
    public string? LaborCost { get; init; }

    /// <summary>Gets the cost of the parts.</summary>
    public string? PartsCost { get; init; }

    /// <summary>Gets the cost of external services.</summary>
    public string? ExternalServiceCost { get; init; }

    /// <summary>Gets the total cost.</summary>
    public string? TotalCost { get; init; }

    /// <summary>Gets a value indicating whether the cost was capitalized.</summary>
    public bool CapitalizeAsUpgrade { get; init; }

    /// <summary>Gets the condition after the work.</summary>
    public string? ConditionAfterMaintenance { get; init; }

    /// <summary>Gets the meter reading at completion.</summary>
    public string? MeterReadingAtCompletion { get; init; }

    /// <summary>Gets the technician.</summary>
    public Guid? AssignedTechnicianId { get; init; }

    /// <summary>Gets the journal entry.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets a value indicating whether an approval locks the order.</summary>
    public bool IsLocked { get; init; }

    /// <summary>Gets the problem.</summary>
    public string? ProblemDescription { get; init; }

    /// <summary>Gets the resolution notes.</summary>
    public string? ResolutionNotes { get; init; }
}
