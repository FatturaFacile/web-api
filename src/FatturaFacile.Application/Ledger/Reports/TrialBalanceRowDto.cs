// <copyright file="TrialBalanceRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// An account of the trial balance.
/// </summary>
/// <param name="AccountId">The account.</param>
/// <param name="AccountCode">The account code.</param>
/// <param name="AccountName">The account name.</param>
/// <param name="AccountType">The account type.</param>
/// <param name="Debit">The debit posted in the period with four decimals; <see langword="null"/> in the two-column layout.</param>
/// <param name="Credit">The credit posted in the period with four decimals; <see langword="null"/> in the two-column layout.</param>
/// <param name="BalanceDebit">The closing balance when it is a debit, with four decimals.</param>
/// <param name="BalanceCredit">The closing balance when it is a credit, with four decimals.</param>
public sealed record TrialBalanceRowDto(
    Guid AccountId,
    string AccountCode,
    string AccountName,
    string AccountType,
    string? Debit,
    string? Credit,
    string BalanceDebit,
    string BalanceCredit);
