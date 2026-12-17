// <copyright file="CmmsWorkOrderSheetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Plans;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>A work order with its checklist, labour and parts.</summary>
public sealed record CmmsWorkOrderSheetDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the type.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the priority.</summary>
    public string Priority { get; init; } = string.Empty;

    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the code and name of the asset.</summary>
    public CmmsAssetReferenceDto? Asset { get; init; }

    /// <summary>Gets the plan.</summary>
    public Guid? PlanId { get; init; }

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the failure mode.</summary>
    public string? FailureMode { get; init; }

    /// <summary>Gets the symptom.</summary>
    public string? Symptom { get; init; }

    /// <summary>Gets the root cause.</summary>
    public string? RootCause { get; init; }

    /// <summary>Gets the resolution.</summary>
    public string? ResolutionNotes { get; init; }

    /// <summary>Gets why the order waits for parts.</summary>
    public string? WaitingReason { get; init; }

    /// <summary>Gets when the asset failed.</summary>
    public DateTime? FailedAt { get; init; }

    /// <summary>Gets when the work is planned.</summary>
    public DateTime? ScheduledFor { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly? DueDate { get; init; }

    /// <summary>Gets when the work started.</summary>
    public DateTime? StartedAt { get; init; }

    /// <summary>Gets when the work was completed.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets when the asset was restored.</summary>
    public DateTime? RestoredAt { get; init; }

    /// <summary>Gets when the order was closed.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets the downtime.</summary>
    public int DowntimeMinutes { get; init; }

    /// <summary>Gets the booked minutes.</summary>
    public int LaborMinutes { get; init; }

    /// <summary>Gets the labour cost.</summary>
    public decimal LaborCost { get; init; }

    /// <summary>Gets the cost of the consumed parts.</summary>
    public decimal PartsCost { get; init; }

    /// <summary>Gets the total cost.</summary>
    public decimal TotalCost { get; init; }

    /// <summary>Gets the assigned user.</summary>
    public Guid? AssignedToUserId { get; init; }

    /// <summary>Gets the technician.</summary>
    public Guid? TechnicianId { get; init; }

    /// <summary>Gets who asked for the work.</summary>
    public Guid? RequestedBy { get; init; }

    /// <summary>Gets the statuses the order can move to.</summary>
    public IReadOnlyList<string> AllowedTransitions { get; init; } = [];

    /// <summary>Gets the checklist, not listed by the list.</summary>
    public IReadOnlyList<CmmsWorkOrderTaskDto>? Tasks { get; init; }

    /// <summary>Gets the labour, not listed by the list.</summary>
    public IReadOnlyList<CmmsWorkOrderTimeLogDto>? TimeLogs { get; init; }

    /// <summary>Gets the parts, not listed by the list.</summary>
    public IReadOnlyList<CmmsWorkOrderMaterialDto>? Parts { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
