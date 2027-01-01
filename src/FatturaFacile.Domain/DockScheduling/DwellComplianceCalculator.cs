// <copyright file="DwellComplianceCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DockScheduling;

/// <summary>Computes the dwell time and who is liable for it.</summary>
public static class DwellComplianceCalculator
{
    /// <summary>Calculate.</summary>
    /// <param name="times">The times.</param>
    /// <param name="gracePeriodMinutes">The grace period minutes.</param>
    /// <param name="lateToleranceMinutes">The late tolerance minutes.</param>
    /// <param name="forceMajeure">The force majeure.</param>
    /// <param name="now">The now.</param>
    /// <returns>The result.</returns>
    public static DwellMetrics Calculate(DwellTimes times, int gracePeriodMinutes, int lateToleranceMinutes, bool forceMajeure, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(times);
        if (times.Arrival is not { } arrival)
        {
            return new DwellMetrics(0, IsCarrierOutOfWindow: false, 0, 0, 0, gracePeriodMinutes, 0, forceMajeure ? DockStatuses.ForceMajeure : DockStatuses.WithinGracePeriod);
        }

        var delay = times.ScheduledStart is { } start ? Math.Max(0, Minutes(start, arrival)) : 0;
        var early = times.ScheduledStart is { } planned ? Math.Max(0, Minutes(arrival, planned)) : 0;
        var outOfWindow = delay > lateToleranceMinutes;
        var end = times.Exit ?? now;
        var total = Math.Max(0, Minutes(arrival, end));
        var waiting = Math.Max(0, Minutes(arrival, times.Called ?? end));
        var active = times.Started is { } started ? Math.Max(0, Minutes(started, times.Completed ?? end)) : 0;
        var excess = Math.Max(0, total - early - gracePeriodMinutes);
        var classification = DockStatuses.WithinGracePeriod;
        if (forceMajeure)
        {
            classification = DockStatuses.ForceMajeure;
        }
        else if (outOfWindow)
        {
            classification = DockStatuses.CarrierLateArrivalExcluded;
        }
        else if (excess > 0)
        {
            classification = DockStatuses.FacilityDelayDemurrageRisk;
        }

        return new DwellMetrics(delay, outOfWindow, total, waiting, active, gracePeriodMinutes, excess, classification);
    }

    private static int Minutes(DateTime from, DateTime to) => (int)((to - from).TotalSeconds / 60);
}
