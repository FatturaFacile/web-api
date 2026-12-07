// <copyright file="Us1099SummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// The 1099 summary of a year (Laravel "Us1099Controller@summary"): the position of every recipient paid during the year, the
/// reportable totals per form and the overall totals.
/// </summary>
/// <param name="Year">The calendar year.</param>
/// <param name="Currency">The currency of the amounts.</param>
/// <param name="Recipients">The recipients, by name.</param>
/// <param name="Forms">The reportable totals per form.</param>
/// <param name="Totals">The overall totals.</param>
public sealed record Us1099SummaryDto(
    int Year,
    string Currency,
    IReadOnlyList<Us1099SummaryRecipientDto> Recipients,
    IReadOnlyList<Us1099SummaryFormDto> Forms,
    Us1099SummaryTotalsDto Totals);
