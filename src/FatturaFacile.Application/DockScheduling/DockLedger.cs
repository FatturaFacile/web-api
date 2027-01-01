// <copyright file="DockLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DockScheduling;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The append-only, hash chained dwell time ledger and the figures derived from it.</summary>
/// <param name="milestones">The milestones.</param>
/// <param name="settings">The settings.</param>
/// <param name="clock">The clock.</param>
public sealed class DockLedger(IRepository<DockMilestone> milestones, DockSettingsReader settings, IDateTimeProvider clock)
{
    /// <summary>Computes the dwell figures of a booking.</summary>
    /// <param name="booking">The booking.</param>
    /// <param name="current">The current.</param>
    /// <param name="now">The now.</param>
    /// <returns>The result.</returns>
    public static DwellMetrics Metrics(DockBooking booking, DockSettingsDto current, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(booking);
        ArgumentNullException.ThrowIfNull(current);
        var times = new DwellTimes(
            DockTime.Utc(booking.ScheduledStartAt),
            DockTime.Utc(booking.GateCheckInAt),
            DockTime.Utc(booking.CalledToDockAt),
            DockTime.Utc(booking.OperationsStartedAt),
            DockTime.Utc(booking.OperationsCompletedAt),
            DockTime.Utc(booking.GateExitAt));
        return DwellComplianceCalculator.Calculate(
            times,
            booking.GracePeriodMinutes ?? current.GracePeriodMinutes,
            current.LateArrivalToleranceMinutes,
            !string.IsNullOrEmpty(booking.ForceMajeureReason),
            now);
    }

    /// <summary>Tells whether the hash chain of the milestones is intact.</summary>
    /// <param name="entries">The entries.</param>
    /// <returns>The result.</returns>
    public static bool Verify(IReadOnlyList<DockMilestone> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        string? previous = null;
        foreach (var entry in entries)
        {
            if (!string.Equals(entry.PreviousHash, previous, StringComparison.Ordinal) || !string.Equals(entry.Hash, Digest(entry), StringComparison.Ordinal))
            {
                return false;
            }

            previous = entry.Hash;
        }

        return true;
    }

    /// <summary>Reads the milestones of a booking in chain order.</summary>
    /// <param name="bookingId">The booking id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IReadOnlyList<DockMilestone>> EntriesAsync(Guid bookingId, CancellationToken cancellationToken) =>
        [.. (await milestones.ListAsync(m => m.BookingId == bookingId, cancellationToken).ConfigureAwait(false)).OrderBy(m => m.Sequence)];

    /// <summary>Appends a milestone to the chain of a booking, once per kind.</summary>
    /// <param name="booking">The booking.</param>
    /// <param name="milestone">The milestone.</param>
    /// <param name="context">The context.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes with the operation.</returns>
    public Task RecordAsync(DockBooking booking, string milestone, IReadOnlyDictionary<string, string>? context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(booking);
        return RecordCoreAsync(booking, milestone, context, cancellationToken);
    }

    private static string Digest(DockMilestone entry) => DockTokens.Hash(string.Join(
        '|',
        entry.BookingId,
        entry.Sequence.ToString(CultureInfo.InvariantCulture),
        entry.Milestone,
        new DateTimeOffset(DockTime.Utc(entry.OccurredAt)).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture),
        entry.PreviousHash,
        entry.Context));

    private async Task RecordCoreAsync(DockBooking booking, string milestone, IReadOnlyDictionary<string, string>? context, CancellationToken cancellationToken)
    {
        var entries = await EntriesAsync(booking.Id, cancellationToken).ConfigureAwait(false);
        if (entries.Any(e => string.Equals(e.Milestone, milestone, StringComparison.Ordinal)))
        {
            return;
        }

        var last = entries.Count > 0 ? entries[^1] : null;
        var entry = new DockMilestone
        {
            TenantId = booking.TenantId,
            CompanyId = booking.CompanyId,
            BookingId = booking.Id,
            Sequence = (last?.Sequence ?? 0) + 1,
            Milestone = milestone,
            OccurredAt = clock.UtcNow,
            PreviousHash = last?.Hash,
            Context = context is null ? null : DockTime.Write(new SortedDictionary<string, string>(context.ToDictionary(StringComparer.Ordinal), StringComparer.Ordinal)),
        };
        entry.Hash = Digest(entry);
        await milestones.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        booking.GracePeriodMinutes ??= (await settings.GetAsync(cancellationToken).ConfigureAwait(false)).GracePeriodMinutes;
    }
}
