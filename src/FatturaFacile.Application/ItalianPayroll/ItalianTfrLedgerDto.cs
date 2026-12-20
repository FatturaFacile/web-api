// <copyright file="ItalianTfrLedgerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>The severance pay (TFR) accrued month by month in a year.</summary>
/// <param name="Year">The year.</param>
/// <param name="LegalEntityId">The legal entity, null for the whole company.</param>
/// <param name="FoiPercent">The yearly increase of the FOI index that was given, null when none.</param>
/// <param name="RevaluationRatePercent">The yearly revaluation rate (1.5 percent plus 75 percent of the index), null when no index was given.</param>
/// <param name="Months">The twelve months.</param>
/// <param name="Totals">The totals of the year.</param>
public sealed record ItalianTfrLedgerDto(
    int Year,
    Guid? LegalEntityId,
    string? FoiPercent,
    string? RevaluationRatePercent,
    IReadOnlyList<ItalianTfrLedgerMonthDto> Months,
    ItalianTfrLedgerMonthDto Totals);
