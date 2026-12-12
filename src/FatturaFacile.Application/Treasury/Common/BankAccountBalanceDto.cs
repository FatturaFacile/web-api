// <copyright file="BankAccountBalanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Common;

/// <summary>
/// The balance of a bank account on a day, three ways: in the books, on the last statement and in the bank snapshot.
/// </summary>
/// <param name="BankAccountId">The bank account.</param>
/// <param name="BankName">The name of the bank.</param>
/// <param name="Iban">The IBAN.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Date">The day.</param>
/// <param name="BookBalance">The balance of the ledger account of the bank, or <see langword="null"/> without a ledger account.</param>
/// <param name="StatementBalance">The closing balance of the latest statement up to the day, or <see langword="null"/>.</param>
/// <param name="StatementDate">The day of that statement.</param>
/// <param name="SnapshotBalance">The booked balance the bank reported for the day, or <see langword="null"/>.</param>
/// <param name="CurrentBalance">The running balance of the account.</param>
public sealed record BankAccountBalanceDto(
    Guid BankAccountId,
    string BankName,
    string Iban,
    string Currency,
    DateOnly Date,
    decimal? BookBalance,
    decimal? StatementBalance,
    DateOnly? StatementDate,
    decimal? SnapshotBalance,
    decimal CurrentBalance);
