// <copyright file="RunFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>The filters of the list of runs (Laravel "RunController@index"): exact matches.</summary>
/// <param name="Status">The status.</param>
/// <param name="PeriodKey">The period, as "yyyy-MM".</param>
/// <param name="ScheduleId">The schedule.</param>
public sealed record RunFilter(string? Status = null, string? PeriodKey = null, Guid? ScheduleId = null)
{
    /// <summary>Narrows the runs with the filters that were sent.</summary>
    /// <param name="query">The runs.</param>
    /// <returns>The narrowed runs.</returns>
    public IQueryable<ApportionmentRun> Apply(IQueryable<ApportionmentRun> query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var narrowed = query;
        if (!string.IsNullOrWhiteSpace(Status))
        {
            narrowed = narrowed.Where(r => r.Status == Status);
        }

        if (!string.IsNullOrWhiteSpace(PeriodKey))
        {
            narrowed = narrowed.Where(r => r.PeriodKey == PeriodKey);
        }

        if (ScheduleId is { } schedule)
        {
            narrowed = narrowed.Where(r => r.ApportionmentScheduleId == schedule);
        }

        return narrowed;
    }
}
