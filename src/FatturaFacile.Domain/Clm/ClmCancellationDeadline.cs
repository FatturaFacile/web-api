// <copyright file="ClmCancellationDeadline.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// The pure rules of the cancellation notice deadline of a contract and of the radar buckets.
/// </summary>
public static class ClmCancellationDeadline
{
    /// <summary>Calculates the last day a termination notice is valid.</summary>
    /// <param name="initialEndDate">The end of the current term, or null.</param>
    /// <param name="terminationNoticeDays">The days of notice (negative values count as zero).</param>
    /// <param name="renewalType">The renewal type, see <see cref="ClmRenewalTypes"/>.</param>
    /// <returns>The end of the term minus the notice, or null for a perpetual contract or a contract without an end.</returns>
    public static DateOnly? Calculate(DateOnly? initialEndDate, int terminationNoticeDays, string renewalType)
    {
        return string.Equals(renewalType, ClmRenewalTypes.Perpetual, StringComparison.Ordinal) || initialEndDate is not { } end
            ? null
            : end.AddDays(-Math.Max(0, terminationNoticeDays));
    }

    /// <summary>Counts the days from today to the deadline.</summary>
    /// <param name="lastValidCancellationDate">The deadline, or null.</param>
    /// <param name="today">Today.</param>
    /// <returns>The days left (negative when the deadline has passed), or null without a deadline.</returns>
    public static int? DaysRemaining(DateOnly? lastValidCancellationDate, DateOnly today) =>
        lastValidCancellationDate is { } deadline ? deadline.DayNumber - today.DayNumber : null;

    /// <summary>Puts a deadline into a radar bucket.</summary>
    /// <param name="lastValidCancellationDate">The deadline, or null.</param>
    /// <param name="today">Today.</param>
    /// <returns>The bucket, see <see cref="ClmRadarBuckets"/>, or null without a deadline.</returns>
    public static string? ClassifyBucket(DateOnly? lastValidCancellationDate, DateOnly today) =>
        DaysRemaining(lastValidCancellationDate, today) switch
        {
            null => null,
            < 0 => ClmRadarBuckets.Overdue,
            <= 30 => ClmRadarBuckets.Critical30,
            <= 60 => ClmRadarBuckets.Warning60,
            <= 90 => ClmRadarBuckets.Watch90,
            _ => ClmRadarBuckets.Safe,
        };
}
