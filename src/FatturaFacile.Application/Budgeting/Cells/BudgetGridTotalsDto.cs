// <copyright file="BudgetGridTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Cells;

/// <summary>The totals of the grid.</summary>
public sealed record BudgetGridTotalsDto
{
    /// <summary>Gets the total of the version.</summary>
    public string Total { get; init; } = "0.00";

    /// <summary>Gets the totals by column number.</summary>
    public IReadOnlyDictionary<int, string> Slots { get; init; } = new Dictionary<int, string>();
}
