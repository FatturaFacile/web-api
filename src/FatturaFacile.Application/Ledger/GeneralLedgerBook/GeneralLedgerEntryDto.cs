// <copyright file="GeneralLedgerEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// A line of the general ledger listing.
/// </summary>
/// <param name="JournalEntryId">The journal.</param>
/// <param name="Date">The posting date in the requested date format.</param>
/// <param name="EntryNumber">The number of the journal.</param>
/// <param name="Source">The type of the document the journal comes from, if any.</param>
/// <param name="AccountCode">The code of the account.</param>
/// <param name="AccountName">The name of the account.</param>
/// <param name="Description">The description of the line.</param>
/// <param name="Debit">The debit.</param>
/// <param name="Credit">The credit.</param>
public sealed record GeneralLedgerEntryDto(
    Guid JournalEntryId,
    string Date,
    string EntryNumber,
    string? Source,
    string AccountCode,
    string AccountName,
    string Description,
    decimal Debit,
    decimal Credit);
