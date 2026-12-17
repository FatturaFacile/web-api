// <copyright file="CmmsCalendarItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>A plan in the maintenance schedule.</summary>
public sealed record CmmsCalendarItemDto
{
    /// <summary>Gets the plan.</summary>
    public Guid PlanId { get; init; }

    /// <summary>Gets the plan code.</summary>
    public string PlanCode { get; init; } = string.Empty;

    /// <summary>Gets the plan name.</summary>
    public string PlanName { get; init; } = string.Empty;

    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the asset code.</summary>
    public string? AssetCode { get; init; }

    /// <summary>Gets the asset name.</summary>
    public string? AssetName { get; init; }

    /// <summary>Gets the date shown.</summary>
    public DateOnly DueDate { get; init; }

    /// <summary>Gets the trigger.</summary>
    public string TriggerType { get; init; } = string.Empty;

    /// <summary>Gets the priority.</summary>
    public string Priority { get; init; } = string.Empty;

    /// <summary>Gets the open work order.</summary>
    public Guid? WorkOrderId { get; init; }

    /// <summary>Gets the state: generated, overdue, due or upcoming.</summary>
    public string State { get; init; } = string.Empty;
}
