// <copyright file="AccountLedgerLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// A posting of the account ledger with the running balance.
/// </summary>
/// <param name="JournalEntryId">The journal.</param>
/// <param name="PostingDate">The posting date.</param>
/// <param name="EntryNumber">The entry number.</param>
/// <param name="JournalNumber">The progressive libro giornale number, once assigned.</param>
/// <param name="Description">The description of the line, or of the journal when the line has none.</param>
/// <param name="Debit">The debit with four decimals.</param>
/// <param name="Credit">The credit with four decimals.</param>
/// <param name="Balance">The balance after the line (debit less credit, from the opening balance), with four decimals.</param>
public sealed record AccountLedgerLineDto(
    Guid JournalEntryId,
    string PostingDate,
    string EntryNumber,
    int? JournalNumber,
    string Description,
    string Debit,
    string Credit,
    string Balance);
