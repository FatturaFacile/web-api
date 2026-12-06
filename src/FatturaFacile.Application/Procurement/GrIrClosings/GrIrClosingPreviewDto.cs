// <copyright file="GrIrClosingPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// What the closing of a period would accrue; nothing is written.
/// </summary>
/// <param name="PeriodKey">The period, as "yyyy-MM".</param>
/// <param name="PeriodEnd">The last day of the period.</param>
/// <param name="ReversalDate">The day the accrual would be reversed.</param>
/// <param name="Accounts">The accounts of the accrual.</param>
/// <param name="Currency">The accounting currency.</param>
/// <param name="TotalAmount">The accrued total (two decimals).</param>
/// <param name="LineCount">The number of accrued lines.</param>
/// <param name="Lines">The accrued lines.</param>
/// <param name="ExistingRun">The closing of the period when it already exists.</param>
public sealed record GrIrClosingPreviewDto(
    string PeriodKey,
    DateOnly PeriodEnd,
    DateOnly ReversalDate,
    GrIrAccountSet Accounts,
    string Currency,
    string TotalAmount,
    int LineCount,
    IReadOnlyList<GrIrAccrualLineDto> Lines,
    GrIrClosingRunDto? ExistingRun);
