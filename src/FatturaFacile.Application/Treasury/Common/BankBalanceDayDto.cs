// <copyright file="BankBalanceDayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Common;

/// <summary>
/// The postings of a day on the ledger account of a bank account and the balance at the end of the day.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="Debit">The debits of the day.</param>
/// <param name="Credit">The credits of the day.</param>
/// <param name="Balance">The balance at the end of the day.</param>
public sealed record BankBalanceDayDto(DateOnly Date, decimal Debit, decimal Credit, decimal Balance);
