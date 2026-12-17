// <copyright file="RecordCostCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Books a cost on a project.</summary>
public sealed record RecordCostCommand : ICommand<CostEntryDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the category.</summary>
    public Optional<string?> CostCategory { get; init; }

    /// <summary>Gets the source type.</summary>
    public Optional<string?> CostSourceType { get; init; }

    /// <summary>Gets the source document.</summary>
    public Optional<Guid?> CostSourceId { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the unit cost.</summary>
    public Optional<decimal?> UnitCost { get; init; }

    /// <summary>Gets the cost.</summary>
    public Optional<decimal?> TotalCost { get; init; }

    /// <summary>Gets the day.</summary>
    public Optional<DateOnly?> IncurredDate { get; init; }

    /// <summary>Gets the phase.</summary>
    public Optional<Guid?> PhaseId { get; init; }

    /// <summary>Gets the task.</summary>
    public Optional<Guid?> TaskId { get; init; }

    /// <summary>Gets the unit.</summary>
    public Optional<string?> Uom { get; init; }

    /// <summary>Gets a value indicating whether it is billable.</summary>
    public Optional<bool?> IsBillable { get; init; }

    /// <summary>Gets the allocations.</summary>
    public IReadOnlyList<AllocationInput> Allocations { get; init; } = [];
}
