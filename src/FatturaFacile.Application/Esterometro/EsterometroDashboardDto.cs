// <copyright file="EsterometroDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Esterometro;

/// <summary>The dashboard of the self-invoices: deadlines, counters and totals.</summary>
/// <param name="AsOf">The day the dashboard is computed for.</param>
/// <param name="NextMonthlyDeadline">The next 15th.</param>
/// <param name="DaysToNextMonthlyDeadline">The days to the next 15th.</param>
/// <param name="Counts">The counters.</param>
/// <param name="TotalsEur">The amounts in euro.</param>
/// <param name="ByDocumentType">The breakdown by document type.</param>
public sealed record EsterometroDashboardDto(
    DateOnly AsOf,
    DateOnly NextMonthlyDeadline,
    int DaysToNextMonthlyDeadline,
    EsterometroCountsDto Counts,
    EsterometroTotalsDto TotalsEur,
    IReadOnlyList<EsterometroTypeBreakdownDto> ByDocumentType);
