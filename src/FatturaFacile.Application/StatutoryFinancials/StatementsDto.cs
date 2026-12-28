// <copyright file="StatementsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The generated statements.</summary>
/// <param name="BalanceSheet">The balance sheet.</param>
/// <param name="IncomeStatement">The income statement.</param>
/// <param name="CashFlow">The cash flow statement.</param>
public sealed record StatementsDto(
    BalanceSheetStatementDto? BalanceSheet,
    IncomeStatementStatementDto? IncomeStatement,
    CashFlowStatementDto? CashFlow);
