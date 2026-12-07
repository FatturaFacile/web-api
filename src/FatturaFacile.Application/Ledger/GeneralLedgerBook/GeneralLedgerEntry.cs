// <copyright file="GeneralLedgerEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// A posted journal line as the general ledger lists it.
/// </summary>
/// <param name="JournalEntryId">The journal.</param>
/// <param name="PostingDate">The posting date.</param>
/// <param name="EntryNumber">The number of the journal.</param>
/// <param name="Source">The type of the document the journal comes from, if any.</param>
/// <param name="AccountCode">The code of the account.</param>
/// <param name="AccountName">The name of the account.</param>
/// <param name="Description">The description of the line, or of the journal when the line has none.</param>
/// <param name="Debit">The debit in the accounting currency.</param>
/// <param name="Credit">The credit in the accounting currency.</param>
public sealed record GeneralLedgerEntry(
    Guid JournalEntryId,
    DateOnly PostingDate,
    string EntryNumber,
    string? Source,
    string AccountCode,
    string AccountName,
    string Description,
    decimal Debit,
    decimal Credit);
