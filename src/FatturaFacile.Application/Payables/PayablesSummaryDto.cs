// <copyright file="PayablesSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The totals of the supplier ledger in one currency.
/// </summary>
/// <param name="TotalOpen">What is open on the invoices.</param>
/// <param name="TotalOverdue">What is overdue.</param>
/// <param name="SkontoSavings">The discount that can still be earned.</param>
/// <param name="BlockedCount">How many items are held.</param>
/// <param name="Currency">The currency.</param>
public sealed record PayablesSummaryDto(
    [property: FixedScaleDecimal(2)] decimal TotalOpen,
    [property: FixedScaleDecimal(2)] decimal TotalOverdue,
    [property: FixedScaleDecimal(2)] decimal SkontoSavings,
    int BlockedCount,
    string Currency);
