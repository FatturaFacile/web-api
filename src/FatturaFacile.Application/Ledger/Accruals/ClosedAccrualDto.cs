// <copyright file="ClosedAccrualDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// An item whose closing entry was posted by the year-end run.
/// </summary>
/// <param name="ItemKey">The key of the item.</param>
/// <param name="AccrualId">The accrual that was stored.</param>
/// <param name="AccrualType">The type.</param>
/// <param name="Amount">The amount of the entry with four decimals.</param>
/// <param name="JournalEntryId">The closing entry.</param>
/// <param name="EntryNumber">The number of the closing entry.</param>
/// <param name="Status">The status of the closing entry.</param>
public sealed record ClosedAccrualDto(string ItemKey, Guid AccrualId, string AccrualType, string Amount, Guid JournalEntryId, string EntryNumber, string Status);
