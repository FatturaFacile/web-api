// <copyright file="QmcWorkOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Maintenance;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>A maintenance work order with its quality and maintenance data.</summary>
public sealed record QmcWorkOrderDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string WorkOrderNumber { get; init; } = string.Empty;

    /// <summary>Gets the kind.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the effective status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the status of the asset module.</summary>
    public string BaseStatus { get; init; } = string.Empty;

    /// <summary>Gets the maintenance type.</summary>
    public string MaintenanceType { get; init; } = string.Empty;

    /// <summary>Gets the priority.</summary>
    public string Priority { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the asset identifier.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the asset.</summary>
    public QmcWorkOrderAssetDto? Asset { get; init; }

    /// <summary>Gets the plan.</summary>
    public Guid? PlanId { get; init; }

    /// <summary>Gets the scheduled date.</summary>
    public DateOnly ScheduledDate { get; init; }

    /// <summary>Gets a value indicating whether it is late.</summary>
    public bool IsOverdue { get; init; }

    /// <summary>Gets when it started.</summary>
    public DateTime? StartedAt { get; init; }

    /// <summary>Gets when it was completed.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets the assigned technician.</summary>
    public Guid? AssignedTechnicianId { get; init; }

    /// <summary>Gets the technicians.</summary>
    public IReadOnlyList<QmcTechnicianDto> Technicians { get; init; } = [];

    /// <summary>Gets the problem.</summary>
    public string? ProblemDescription { get; init; }

    /// <summary>Gets the resolution.</summary>
    public string? ResolutionNotes { get; init; }

    /// <summary>Gets the failure code.</summary>
    public string? FailureCode { get; init; }

    /// <summary>Gets the symptom.</summary>
    public string? Symptom { get; init; }

    /// <summary>Gets the cause.</summary>
    public string? Cause { get; init; }

    /// <summary>Gets the remedy.</summary>
    public string? Remedy { get; init; }

    /// <summary>Gets the non-conformity.</summary>
    public Guid? NcrId { get; init; }

    /// <summary>Gets the condition rule.</summary>
    public Guid? ConditionRuleId { get; init; }

    /// <summary>Gets a value indicating whether the work stops the asset.</summary>
    public bool StopsAsset { get; init; }

    /// <summary>Gets since when parts are awaited.</summary>
    public DateTime? WaitingPartsSince { get; init; }

    /// <summary>Gets who verified.</summary>
    public Guid? VerifiedBy { get; init; }

    /// <summary>Gets when it was verified.</summary>
    public DateTime? VerifiedAt { get; init; }

    /// <summary>Gets a value indicating whether it is locked.</summary>
    public bool IsLocked { get; init; }

    /// <summary>Gets the downtime hours.</summary>
    public string DowntimeHours { get; init; } = string.Empty;

    /// <summary>Gets the downtime entered by hand.</summary>
    public int ManualDowntimeMinutes { get; init; }

    /// <summary>Gets the estimated cost.</summary>
    public string EstimatedCost { get; init; } = string.Empty;

    /// <summary>Gets the labour cost.</summary>
    public string LaborCost { get; init; } = string.Empty;

    /// <summary>Gets the parts cost.</summary>
    public string PartsCost { get; init; } = string.Empty;

    /// <summary>Gets the external service cost.</summary>
    public string ExternalServiceCost { get; init; } = string.Empty;

    /// <summary>Gets the total cost.</summary>
    public string TotalCost { get; init; } = string.Empty;

    /// <summary>Gets the number of tasks.</summary>
    public int TasksTotal { get; init; }

    /// <summary>Gets the number of done tasks.</summary>
    public int TasksDone { get; init; }

    /// <summary>Gets the number of mandatory tasks left.</summary>
    public int RequiredTasksPending { get; init; }

    /// <summary>Gets the tasks, in the full view.</summary>
    public IReadOnlyList<QmcWorkOrderTaskDto>? Tasks { get; init; }

    /// <summary>Gets the consumed parts, in the full view.</summary>
    public IReadOnlyList<WorkOrderPartDto>? Parts { get; init; }
}
