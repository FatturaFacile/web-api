// <copyright file="ConsolidationIncomeStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>The consolidated income statement.</summary>
public sealed record ConsolidationIncomeStatementDto
{
    /// <summary>Gets the revenue.</summary>
    public decimal TotalRevenue { get; init; }

    /// <summary>Gets the expenses.</summary>
    public decimal TotalExpenses { get; init; }

    /// <summary>Gets the result.</summary>
    public decimal NetIncome { get; init; }
}
