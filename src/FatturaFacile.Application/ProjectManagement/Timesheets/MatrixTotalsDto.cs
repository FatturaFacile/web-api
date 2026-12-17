// <copyright file="MatrixTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The totals of the grid.</summary>
public sealed record MatrixTotalsDto
{
    /// <summary>Gets the hours by date.</summary>
    public IReadOnlyDictionary<string, decimal> Daily { get; init; } = new Dictionary<string, decimal>(StringComparer.Ordinal);

    /// <summary>Gets the hours of the week.</summary>
    public decimal Total { get; init; }

    /// <summary>Gets the billable hours.</summary>
    public decimal Billable { get; init; }

    /// <summary>Gets the non billable hours.</summary>
    public decimal NonBillable { get; init; }

    /// <summary>Gets the share of billable hours.</summary>
    public decimal UtilizationPct { get; init; }
}
