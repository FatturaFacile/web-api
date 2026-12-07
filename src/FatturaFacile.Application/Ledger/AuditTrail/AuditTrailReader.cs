// <copyright file="AuditTrailReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.AuditTrail;

/// <summary>
/// Reads the audit trail of the journals (Laravel "LedgerAuditTrail::rows"): the creation, submission, approval, rejection, posting and
/// reversal of every journal of the tenant that happened between two dates (UTC days, both included), oldest first.
/// </summary>
/// <param name="entries">The journal repository.</param>
public sealed class AuditTrailReader(IRepository<JournalEntry> entries)
{
    /// <summary>
    /// Reads the events of a range of days.
    /// </summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The events by instant, then by entry number and by order in the life of a journal.</returns>
    [SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "One predicate over the six event instants of a journal, translated to a single database query.")]
    public async Task<IReadOnlyList<AuditTrailRowDto>> RowsAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var found = await entries.ListAsync(
            e => (e.CreatedAt >= start && e.CreatedAt < end)
                || (e.SubmittedAt >= start && e.SubmittedAt < end)
                || (e.ApprovedAt >= start && e.ApprovedAt < end)
                || (e.RejectedAt >= start && e.RejectedAt < end)
                || (e.PostedAt >= start && e.PostedAt < end)
                || (e.ReversedAt >= start && e.ReversedAt < end),
            cancellationToken).ConfigureAwait(false);
        return
        [
            .. found
                .SelectMany(e => Events(e).Where(x => x.At >= start && x.At < end).Select(x => (Entry: e, x.At, x.Event, x.User)))
                .OrderBy(x => x.At)
                .ThenBy(x => x.Entry.EntryNumber, StringComparer.Ordinal)
                .ThenBy(x => AuditTrailEvents.All.ToList().IndexOf(x.Event))
                .Select(x => new AuditTrailRowDto(
                    LedgerDateFormat.Instant(x.At)!,
                    x.Event,
                    x.User,
                    x.Entry.Id,
                    x.Entry.EntryNumber,
                    x.Entry.JournalNumber,
                    x.Entry.JournalType,
                    x.Entry.Status,
                    x.Entry.Description,
                    AccrualAmounts.Text4(x.Entry.TotalAmount))),
        ];
    }

    private static IEnumerable<(DateTime At, string Event, Guid? User)> Events(JournalEntry entry)
    {
        if (entry.CreatedAt is { } created)
        {
            yield return (created, AuditTrailEvents.Created, entry.CreatedBy);
        }

        if (entry.SubmittedAt is { } submitted)
        {
            yield return (submitted, AuditTrailEvents.Submitted, entry.SubmittedBy);
        }

        if (entry.ApprovedAt is { } approved)
        {
            yield return (approved, AuditTrailEvents.Approved, entry.ApprovedBy);
        }

        if (entry.RejectedAt is { } rejected)
        {
            yield return (rejected, AuditTrailEvents.Rejected, entry.RejectedBy);
        }

        if (entry.PostedAt is { } posted)
        {
            yield return (posted, AuditTrailEvents.Posted, entry.PostedBy);
        }

        if (entry.ReversedAt is { } reversed)
        {
            yield return (reversed, AuditTrailEvents.Reversed, entry.ReversedBy);
        }
    }
}
