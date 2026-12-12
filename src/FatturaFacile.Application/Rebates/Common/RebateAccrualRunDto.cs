// <copyright file="RebateAccrualRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// A supplier rebate accrual run (Laravel "AccrualRunResource").
/// </summary>
/// <param name="Id">The run.</param>
/// <param name="AgreementId">The agreement.</param>
/// <param name="PeriodStart">The first day of the period.</param>
/// <param name="PeriodEnd">The last day of the period.</param>
/// <param name="Status">The status.</param>
/// <param name="BaseAmount">The qualifying volume at the end of the period.</param>
/// <param name="CumulativeRebate">The rebate earned at the end of the period.</param>
/// <param name="DeltaAmount">The rebate accrued by the run.</param>
/// <param name="JournalEntryId">The ledger entry of the accrual.</param>
/// <param name="ReversalJournalEntryId">The ledger entry of the reversal.</param>
/// <param name="ReversedAt">When the run was reversed.</param>
/// <param name="ReversalReason">Why the run was reversed.</param>
/// <param name="Lines">The invoices attributed to the run.</param>
/// <param name="CreatedAt">When the run was created.</param>
public sealed record RebateAccrualRunDto(
    Guid Id,
    Guid AgreementId,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    string Status,
    decimal BaseAmount,
    decimal CumulativeRebate,
    decimal DeltaAmount,
    Guid? JournalEntryId,
    Guid? ReversalJournalEntryId,
    DateTime? ReversedAt,
    string? ReversalReason,
    IReadOnlyList<RebateAccrualLineDto> Lines,
    DateTime? CreatedAt);
