// <copyright file="IntrastatPurchasesAdviceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>The advice for a category of purchases, whose lists are statistical only.</summary>
/// <param name="Model">The model.</param>
/// <param name="QuarterlyTotals">The totals in euro of the quarters measured.</param>
/// <param name="MonthlyListRequired">Whether a quarter reached the threshold.</param>
/// <param name="MonthlyThreshold">The threshold in euro.</param>
/// <param name="StatisticalOnly">Whether the list has statistical value only.</param>
public sealed record IntrastatPurchasesAdviceDto(
    string Model,
    IReadOnlyList<IntrastatQuarterTotalDto> QuarterlyTotals,
    bool MonthlyListRequired,
    long MonthlyThreshold,
    bool StatisticalOnly);
