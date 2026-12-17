// <copyright file="CostEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>A cost booked on a project.</summary>
public sealed record CostEntryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the phase.</summary>
    public Guid? PhaseId { get; init; }

    /// <summary>Gets the task.</summary>
    public Guid? TaskId { get; init; }

    /// <summary>Gets the source type.</summary>
    public string CostSourceType { get; init; } = string.Empty;

    /// <summary>Gets the source document.</summary>
    public Guid CostSourceId { get; init; }

    /// <summary>Gets the category.</summary>
    public string CostCategory { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the unit.</summary>
    public string Uom { get; init; } = string.Empty;

    /// <summary>Gets the unit cost.</summary>
    public decimal UnitCost { get; init; }

    /// <summary>Gets the cost.</summary>
    public decimal TotalCost { get; init; }

    /// <summary>Gets a value indicating whether it is billable.</summary>
    public bool IsBillable { get; init; }

    /// <summary>Gets the invoice.</summary>
    public Guid? InvoiceId { get; init; }

    /// <summary>Gets the day.</summary>
    public DateOnly IncurredDate { get; init; }

    /// <summary>Gets the approval status.</summary>
    public string ApprovalStatus { get; init; } = string.Empty;

    /// <summary>Gets the rejection reason.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Gets when it was recorded.</summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>Gets the allocations.</summary>
    public IReadOnlyList<CostAllocationDto> Allocations { get; init; } = [];
}
