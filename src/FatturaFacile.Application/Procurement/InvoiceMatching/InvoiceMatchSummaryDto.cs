// <copyright file="InvoiceMatchSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The figures of the matching dashboard: the current runs by status, the blocked queue and the automatic matching rate.
/// </summary>
/// <param name="Total">The current runs.</param>
/// <param name="ByStatus">The current runs by status.</param>
/// <param name="BlockedCount">The runs that block the payment.</param>
/// <param name="BlockedAmount">The invoiced value waiting in the blocked queue.</param>
/// <param name="AutoMatchRate">The share of the runs that cleared without a person, in percent (one decimal).</param>
/// <param name="GrIrClearedAmount">The accrual the cleared runs clear.</param>
public sealed record InvoiceMatchSummaryDto(
    int Total,
    IReadOnlyDictionary<string, int> ByStatus,
    int BlockedCount,
    string BlockedAmount,
    decimal AutoMatchRate,
    string GrIrClearedAmount);
