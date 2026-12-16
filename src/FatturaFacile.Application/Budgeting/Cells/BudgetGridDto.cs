// <copyright file="BudgetGridDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Cells;

/// <summary>The grid of a version: one row per account, cost center and project against the periods.</summary>
public sealed record BudgetGridDto
{
    /// <summary>Gets the version.</summary>
    public Guid VersionId { get; init; }

    /// <summary>Gets the granularity.</summary>
    public string Granularity { get; init; } = string.Empty;

    /// <summary>Gets the columns.</summary>
    public IReadOnlyList<BudgetGridSlotDto> Slots { get; init; } = [];

    /// <summary>Gets the rows.</summary>
    public IReadOnlyList<BudgetGridRowDto> Rows { get; init; } = [];

    /// <summary>Gets the totals.</summary>
    public BudgetGridTotalsDto Totals { get; init; } = new();
}
