// <copyright file="ChangeOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>A change order.</summary>
public sealed record ChangeOrderDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the number.</summary>
    public string OrderNumber { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the scope.</summary>
    public string ScopeDescription { get; init; } = string.Empty;

    /// <summary>Gets the cost impact.</summary>
    public decimal CostImpactAmount { get; init; }

    /// <summary>Gets the revenue impact.</summary>
    public decimal RevenueImpactAmount { get; init; }

    /// <summary>Gets the schedule impact.</summary>
    public int ScheduleImpactDays { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets when it was approved.</summary>
    public DateTime? ApprovedAt { get; init; }

    /// <summary>Gets the rejection reason.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<ChangeOrderLineDto> Lines { get; init; } = [];
}
