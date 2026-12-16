// <copyright file="AllocationRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>An allocation run (Laravel "AllocationRunResource").</summary>
public sealed record AllocationRunDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the fiscal month.</summary>
    public int FiscalMonth { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the amount moved.</summary>
    public decimal TotalAllocatedAmount { get; init; }

    /// <summary>Gets the user who posted the run.</summary>
    public Guid? ExecutedBy { get; init; }

    /// <summary>Gets when the run was posted.</summary>
    public DateTime? ExecutedAt { get; init; }

    /// <summary>Gets when the run was reversed.</summary>
    public DateTime? ReversedAt { get; init; }
}
