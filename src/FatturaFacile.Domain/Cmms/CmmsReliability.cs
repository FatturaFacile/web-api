// <copyright file="CmmsReliability.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Cmms;

/// <summary>
/// MTTR = downtime / failures; MTBF = (scheduled hours - downtime) / failures; availability = MTBF / (MTBF + MTTR), 100 % without failures. The
/// downtime of a failure is clipped to the period.
/// </summary>
public static class CmmsReliability
{
    /// <summary>Computes the figures of a period.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="from">The start of the period.</param>
    /// <param name="to">The end of the period.</param>
    /// <param name="operatingHoursPerDay">The scheduled hours per day; the sum for a group of assets.</param>
    /// <param name="now">The current time: nothing after it counts.</param>
    /// <returns>The figures.</returns>
    public static CmmsReliabilityMetrics Calculate(IEnumerable<CmmsFailure> failures, DateTime from, DateTime to, decimal operatingHoursPerDay, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(failures);
        var end = now < from ? from : now;
        end = to < end ? to : end;
        var count = 0;
        var downtime = 0m;
        var repair = 0m;
        var repairs = 0;
        foreach (var failure in failures)
        {
            var restored = failure.RestoredAt ?? end;
            if (restored < from || failure.FailedAt > end)
            {
                continue;
            }

            count++;
            downtime += Math.Max(0m, Seconds(failure.FailedAt > from ? failure.FailedAt : from, restored < end ? restored : end));
            if (failure is { StartedAt: { } started, CompletedAt: { } completed } && completed >= started)
            {
                repair += Seconds(started, completed);
                repairs++;
            }
        }

        var scheduled = Math.Max(0m, Seconds(from, end) / 3600m) * Math.Max(0m, operatingHoursPerDay) / 24m;
        var down = downtime / 3600m;
        var operating = Math.Max(0m, scheduled - down);
        if (count == 0)
        {
            return new CmmsReliabilityMetrics(0, 0, Round(operating), MttrHours: null, MtbfHours: null, 100m, ActiveRepairMttrHours: null);
        }

        var mttr = down / count;
        var mtbf = operating / count;
        var availability = mtbf + mttr > 0m ? mtbf / (mtbf + mttr) * 100m : 0m;
        return new CmmsReliabilityMetrics(
            count,
            (int)Math.Round(downtime / 60m, MidpointRounding.AwayFromZero),
            Round(operating),
            Round(mttr),
            Round(mtbf),
            Round(availability),
            repairs > 0 ? Round(repair / 3600m / repairs) : null);
    }

    private static decimal Seconds(DateTime start, DateTime end) => (decimal)(end - start).Ticks / TimeSpan.TicksPerSecond;

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
