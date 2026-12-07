// <copyright file="TrialBalanceTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// The totals of a trial balance.
/// </summary>
/// <param name="Debit">The debit posted in the period with four decimals; <see langword="null"/> in the two-column layout.</param>
/// <param name="Credit">The credit posted in the period with four decimals; <see langword="null"/> in the two-column layout.</param>
/// <param name="BalanceDebit">The debit balances with four decimals.</param>
/// <param name="BalanceCredit">The credit balances with four decimals.</param>
public sealed record TrialBalanceTotalsDto(string? Debit, string? Credit, string BalanceDebit, string BalanceCredit);
