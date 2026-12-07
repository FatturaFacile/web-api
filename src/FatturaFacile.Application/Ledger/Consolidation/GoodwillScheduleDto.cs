// <copyright file="GoodwillScheduleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// The goodwill schedule of a consolidation run (Laravel "ConsolidationRunController@goodwillSchedule"): the goodwill of every acquisition
/// up to the period of the run, with the totals. Amounts are text with four decimals in the group currency.
/// </summary>
/// <param name="RunId">The run.</param>
/// <param name="GroupCurrency">The currency of the figures.</param>
/// <param name="PeriodEnd">The last day of the period of the run, as yyyy-MM-dd.</param>
/// <param name="GoodwillMethod">The goodwill method of the group.</param>
/// <param name="AmortisationYears">The years of the straight line amortisation, if any.</param>
/// <param name="Acquisitions">The acquisitions, the oldest first.</param>
/// <param name="TotalGoodwill">The goodwill of all the acquisitions at acquisition.</param>
/// <param name="TotalAmortisation">The amortisation of all the acquisitions up to the period.</param>
/// <param name="TotalImpairment">The impairments of all the acquisitions up to the period.</param>
/// <param name="TotalClosing">The goodwill that is left at the end of the period.</param>
public sealed record GoodwillScheduleDto(
    Guid RunId,
    string GroupCurrency,
    string PeriodEnd,
    string GoodwillMethod,
    int? AmortisationYears,
    IReadOnlyList<GoodwillAcquisitionDto> Acquisitions,
    string TotalGoodwill,
    string TotalAmortisation,
    string TotalImpairment,
    string TotalClosing)
{
    /// <summary>
    /// Builds the schedule of a run.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="group">The group with its goodwill policies.</param>
    /// <param name="acquisitions">The acquisitions with their adjustments, impairments and rates.</param>
    /// <returns>The DTO.</returns>
    public static GoodwillScheduleDto Build(ConsolidationRun run, ConsolidationGroup group, IReadOnlyList<AcquisitionInput> acquisitions)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(acquisitions);
        var results = acquisitions.Select(a => GoodwillCalculator.Compute(group, a, run.PeriodEnd)).ToList();
        var years = results.SelectMany(r => r.Schedule).ToList();
        return new GoodwillScheduleDto(
            run.Id,
            run.GroupCurrency,
            LedgerDateFormat.Day(run.PeriodEnd),
            group.GoodwillMethod,
            group.GoodwillAmortisationYears,
            [.. results.Select(GoodwillAcquisitionDto.From)],
            ConsolidationNumbers.Text(results.Sum(r => r.Goodwill)),
            ConsolidationNumbers.Text(years.Sum(r => r.Amortisation)),
            ConsolidationNumbers.Text(years.Sum(r => r.Impairment)),
            ConsolidationNumbers.Text(results.Sum(r => r.Closing)));
    }
}
