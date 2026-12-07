// <copyright file="GoodwillYearDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// One fiscal year of the goodwill schedule of an acquisition, amounts as text with four decimals.
/// </summary>
/// <param name="Year">The fiscal year.</param>
/// <param name="Opening">The goodwill at the beginning of the year.</param>
/// <param name="Amortisation">The amortisation of the year.</param>
/// <param name="Impairment">The impairment of the year.</param>
/// <param name="Closing">The goodwill at the end of the year.</param>
public sealed record GoodwillYearDto(int Year, string Opening, string Amortisation, string Impairment, string Closing)
{
    /// <summary>
    /// Builds the DTO of a row of the schedule.
    /// </summary>
    /// <param name="row">The row.</param>
    /// <returns>The DTO.</returns>
    public static GoodwillYearDto From(GoodwillScheduleRow row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return new GoodwillYearDto(row.Year, ConsolidationNumbers.Text(row.Opening), ConsolidationNumbers.Text(row.Amortisation), ConsolidationNumbers.Text(row.Impairment), ConsolidationNumbers.Text(row.Closing));
    }
}
