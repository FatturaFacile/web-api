// <copyright file="CostBooking.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>What job costing books.</summary>
public sealed record CostBooking
{
    /// <summary>Gets the category.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets the source type.</summary>
    public string SourceType { get; init; } = string.Empty;

    /// <summary>Gets the source document.</summary>
    public Guid SourceId { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the unit cost.</summary>
    public decimal UnitCost { get; init; }

    /// <summary>Gets the cost.</summary>
    public decimal TotalCost { get; init; }

    /// <summary>Gets the day.</summary>
    public DateOnly IncurredDate { get; init; }

    /// <summary>Gets the phase.</summary>
    public Guid? PhaseId { get; init; }

    /// <summary>Gets the task.</summary>
    public Guid? TaskId { get; init; }

    /// <summary>Gets the unit.</summary>
    public string Uom { get; init; } = "PCE";

    /// <summary>Gets a value indicating whether it is billable.</summary>
    public bool IsBillable { get; init; } = true;

    /// <summary>Gets the approval status.</summary>
    public string ApprovalStatus { get; init; } = PrjCostVocabulary.Approved;

    /// <summary>Gets the task shares.</summary>
    public IReadOnlyList<(Guid TaskId, decimal Percentage)> Allocations { get; init; } = [];
}
