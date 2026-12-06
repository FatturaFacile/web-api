// <copyright file="AccrualKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// The totals of the year-end accruals and deferrals schedule, over every item of the fiscal year before the row filters.
/// </summary>
/// <param name="PrepaidExpenseTotal">The transitory total of the prepaid expenses (risconti attivi).</param>
/// <param name="DeferredRevenueTotal">The transitory total of the deferred revenues (risconti passivi).</param>
/// <param name="AccruedRevenueTotal">The transitory total of the accrued revenues (ratei attivi).</param>
/// <param name="AccruedExpenseTotal">The transitory total of the accrued expenses (ratei passivi).</param>
/// <param name="TotalRecognized">The total recognised in the fiscal year.</param>
/// <param name="TotalTransitory">The total of the transitory shares.</param>
/// <param name="PendingClosingCount">The items that wait for their closing entry.</param>
/// <param name="ClosingPostedCount">The items with a closing entry.</param>
/// <param name="PendingReversalCount">The items whose reversal is still to be posted.</param>
/// <param name="ReversalPostedCount">The items with a reversal entry.</param>
public sealed record AccrualKpisDto(
    string PrepaidExpenseTotal,
    string DeferredRevenueTotal,
    string AccruedRevenueTotal,
    string AccruedExpenseTotal,
    string TotalRecognized,
    string TotalTransitory,
    int PendingClosingCount,
    int ClosingPostedCount,
    int PendingReversalCount,
    int ReversalPostedCount);
