// <copyright file="MrpRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>An MRP run with its totals and, on a single read, its results.</summary>
public sealed record MrpRunDto
{
    /// <summary>Gets the run.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string RunNumber { get; init; } = string.Empty;

    /// <summary>Gets the type.</summary>
    public string RunType { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the first day of the horizon.</summary>
    public DateOnly HorizonStartDate { get; init; }

    /// <summary>Gets the last day of the horizon.</summary>
    public DateOnly HorizonEndDate { get; init; }

    /// <summary>Gets the netted items.</summary>
    public int TotalItemsProcessed { get; init; }

    /// <summary>Gets the planned orders written.</summary>
    public int TotalPlannedOrders { get; init; }

    /// <summary>Gets the items with a shortage.</summary>
    public int TotalShortages { get; init; }

    /// <summary>Gets the user who ran it.</summary>
    public Guid? ExecutedBy { get; init; }

    /// <summary>Gets when it ran.</summary>
    public DateTime ExecutedAt { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>Gets the planned orders.</summary>
    public IReadOnlyList<MrpPlannedOrderDto>? PlannedOrders { get; init; }

    /// <summary>Gets the shortages.</summary>
    public IReadOnlyList<MrpShortageDto>? Shortages { get; init; }
}
