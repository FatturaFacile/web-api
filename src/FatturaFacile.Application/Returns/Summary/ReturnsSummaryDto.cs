// <copyright file="ReturnsSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Summary;

/// <summary>
/// The returns dashboard of a period (Laravel "ReturnsSummaryService::summarize"), over the customer returns.
/// </summary>
/// <param name="Period">The period.</param>
/// <param name="Totals">The totals.</param>
/// <param name="ByReason">The returns by reason.</param>
/// <param name="ByProduct">The return rate of the products.</param>
/// <param name="Ageing">The open returns by age.</param>
/// <param name="ByStatus">The returns of the period by status.</param>
public sealed record ReturnsSummaryDto(
    ReturnsSummaryPeriodDto Period,
    ReturnsSummaryTotalsDto Totals,
    IReadOnlyList<ReturnsSummaryReasonDto> ByReason,
    IReadOnlyList<ReturnsSummaryProductDto> ByProduct,
    IReadOnlyList<ReturnsSummaryAgeingDto> Ageing,
    IReadOnlyDictionary<string, int> ByStatus);
