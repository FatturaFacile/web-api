// <copyright file="QuadratureResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The rounded statements and the differences the rounding lines absorbed.</summary>
/// <param name="BalanceSheetLeaves">The rounded balance sheet leaves.</param>
/// <param name="IncomeStatementLeaves">The rounded income statement leaves.</param>
/// <param name="BalanceSheetTotals">The balance sheet lines.</param>
/// <param name="IncomeStatementTotals">The income statement lines.</param>
/// <param name="IncomeStatementResidual">The income statement difference.</param>
/// <param name="BalanceSheetResidual">The balance sheet difference.</param>
public sealed record QuadratureResult(
    IReadOnlyDictionary<string, decimal> BalanceSheetLeaves,
    IReadOnlyDictionary<string, decimal> IncomeStatementLeaves,
    IReadOnlyDictionary<string, decimal> BalanceSheetTotals,
    IReadOnlyDictionary<string, decimal> IncomeStatementTotals,
    decimal IncomeStatementResidual,
    decimal BalanceSheetResidual);
