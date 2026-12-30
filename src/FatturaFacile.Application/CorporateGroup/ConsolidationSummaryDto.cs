// <copyright file="ConsolidationSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>The statements of a consolidation run.</summary>
public sealed record ConsolidationSummaryDto
{
    /// <summary>Gets the income statement.</summary>
    public ConsolidationIncomeStatementDto IncomeStatement { get; init; } = new();

    /// <summary>Gets the balance sheet.</summary>
    public ConsolidationBalanceSheetDto BalanceSheet { get; init; } = new();

    /// <summary>Gets the number of intercompany operations eliminated.</summary>
    public int EliminatedTransactions { get; init; }
}
