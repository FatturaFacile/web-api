// <copyright file="GeneralLedgerTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// The totals of the lines of the general ledger listing.
/// </summary>
/// <param name="Count">The number of lines.</param>
/// <param name="Debit">The total debit.</param>
/// <param name="Credit">The total credit.</param>
/// <param name="Balance">The debit less the credit.</param>
public sealed record GeneralLedgerTotalsDto(int Count, decimal Debit, decimal Credit, decimal Balance);
