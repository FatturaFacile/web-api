// <copyright file="ReversedAccrualDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// An accrual whose reversal entry was posted.
/// </summary>
/// <param name="AccrualId">The accrual.</param>
/// <param name="ClosingJournalEntryId">The closing entry that was reversed.</param>
/// <param name="ReversalJournalEntryId">The reversal entry.</param>
/// <param name="ReversalEntryNumber">The number of the reversal entry.</param>
/// <param name="ReversalDate">The date of the reversal.</param>
public sealed record ReversedAccrualDto(Guid AccrualId, Guid ClosingJournalEntryId, Guid ReversalJournalEntryId, string ReversalEntryNumber, string ReversalDate);
