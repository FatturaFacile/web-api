// <copyright file="GrIrClosingRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// A GR/IR period closing.
/// </summary>
/// <param name="Id">The closing.</param>
/// <param name="PeriodKey">The period, as "yyyy-MM".</param>
/// <param name="PeriodEnd">The last day of the period.</param>
/// <param name="Status">The status (posted, reversed or no_accrual).</param>
/// <param name="ReversalStatus">The status of the reversal (pending, posted or not_required).</param>
/// <param name="ReversalDate">The day the accrual is reversed.</param>
/// <param name="AccountingStandard">The accounting standard of the accounts.</param>
/// <param name="ClearingAccountCode">The clearing account code.</param>
/// <param name="AccruedAccountCode">The accrued liability account code.</param>
/// <param name="Currency">The accounting currency.</param>
/// <param name="TotalAmount">The accrued total (two decimals).</param>
/// <param name="LineCount">The number of accrued lines.</param>
/// <param name="JournalEntryId">The journal entry of the accrual (always empty: the general ledger is not ported).</param>
/// <param name="ReversalJournalEntryId">The journal entry of the reversal (always empty).</param>
/// <param name="PostedAt">The moment the closing was posted.</param>
/// <param name="ReversedAt">The moment the accrual was reversed.</param>
/// <param name="ReversalReason">The reason of the reversal.</param>
/// <param name="Lines">The accrued lines, when loaded.</param>
public sealed record GrIrClosingRunDto(
    Guid Id,
    string PeriodKey,
    DateOnly PeriodEnd,
    string Status,
    string ReversalStatus,
    DateOnly ReversalDate,
    string AccountingStandard,
    string ClearingAccountCode,
    string AccruedAccountCode,
    string Currency,
    string TotalAmount,
    int LineCount,
    Guid? JournalEntryId,
    Guid? ReversalJournalEntryId,
    DateTime? PostedAt,
    DateTime? ReversedAt,
    string? ReversalReason,
    IReadOnlyList<GrIrClosingLineDto>? Lines);
