// <copyright file="DailyCheckReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AdventureParks.DailyChecks;

/// <summary>
/// Reads the daily opening checks.
/// </summary>
/// <param name="checks">The checks.</param>
public sealed class DailyCheckReader(IRepository<DailyCourseCheck> checks)
{
    /// <summary>Gets the latest check recorded for a day.</summary>
    /// <param name="day">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The check, or <see langword="null"/> when the day has none.</returns>
    public async Task<DailyCourseCheck?> ForDayAsync(DateOnly day, CancellationToken cancellationToken)
    {
        var rows = await checks.ListAsync(c => c.CheckDate == day, cancellationToken).ConfigureAwait(false);
        return rows.OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id).FirstOrDefault();
    }
}
