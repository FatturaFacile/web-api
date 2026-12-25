// <copyright file="ConsolidationReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Trial balance, eliminations, income statement and balance sheet of a run.</summary>
public sealed record ConsolidationReportDto
{
    /// <summary>Gets the run.</summary>
    public ConsolidationRunHeaderDto Run { get; init; } = new();

    /// <summary>Gets the trial balance.</summary>
    public ConsolidationTrialBalanceDto TrialBalance { get; init; } = new();

    /// <summary>Gets the eliminations.</summary>
    public IReadOnlyList<ConsolidationEliminationDto> Eliminations { get; init; } = [];

    /// <summary>Gets the income statement.</summary>
    public ConsolidationIncomeStatementDto IncomeStatement { get; init; } = new();

    /// <summary>Gets the balance sheet.</summary>
    public ConsolidationBalanceSheetDto BalanceSheet { get; init; } = new();
}
