// <copyright file="LedgerPosting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>A posting to append to a ledger.</summary>
/// <param name="EntryType">The entry type.</param>
/// <param name="Amount">The positive amount.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="Minutes">The minutes of a time entry.</param>
/// <param name="PostingDate">The posting date.</param>
/// <param name="ItemId">The item.</param>
/// <param name="WorkCenterId">The work center.</param>
/// <param name="StandardRate">The standard rate.</param>
/// <param name="Description">The description.</param>
/// <param name="JournalEntryId">The journal entry.</param>
public sealed record LedgerPosting(
    string EntryType,
    decimal Amount,
    decimal Quantity,
    decimal? Minutes,
    DateOnly PostingDate,
    Guid? ItemId,
    Guid? WorkCenterId,
    decimal? StandardRate,
    string Description,
    Guid? JournalEntryId);
