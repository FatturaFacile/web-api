// <copyright file="StatementsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The consolidated statements.</summary>
/// <param name="BalanceSheet">The balance sheet.</param>
/// <param name="IncomeStatement">The income statement.</param>
/// <param name="CashFlow">The cash flow.</param>
/// <param name="EquityChanges">The changes in equity.</param>
public sealed record StatementsDto(BalanceSheetDto BalanceSheet, IncomeStatementDto IncomeStatement, CashFlowDto CashFlow, EquityChangesDto EquityChanges);
