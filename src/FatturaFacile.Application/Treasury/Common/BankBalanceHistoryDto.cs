// <copyright file="BankBalanceHistoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Common;

/// <summary>
/// The day by day balance of a bank account over a period.
/// </summary>
/// <param name="BankAccountId">The bank account.</param>
/// <param name="Currency">The currency.</param>
/// <param name="FromDate">The first day.</param>
/// <param name="ToDate">The last day.</param>
/// <param name="OpeningBalance">The balance before the first day, or <see langword="null"/> without a ledger account.</param>
/// <param name="Days">The days that had postings.</param>
/// <param name="AtEnd">The balances on the last day.</param>
public sealed record BankBalanceHistoryDto(
    Guid BankAccountId,
    string Currency,
    DateOnly FromDate,
    DateOnly ToDate,
    decimal? OpeningBalance,
    IReadOnlyList<BankBalanceDayDto> Days,
    BankAccountBalanceDto AtEnd);
