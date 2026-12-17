// <copyright file="CostAllocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>The share of a cost carried by a task.</summary>
public sealed record CostAllocationDto
{
    /// <summary>Gets the task.</summary>
    public Guid TaskId { get; init; }

    /// <summary>Gets the percentage.</summary>
    public decimal AllocationPercentage { get; init; }

    /// <summary>Gets the amount.</summary>
    public decimal AllocatedAmount { get; init; }
}
