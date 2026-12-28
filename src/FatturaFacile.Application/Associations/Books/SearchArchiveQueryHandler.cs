// <copyright file="SearchArchiveQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Books;

/// <summary>Handles <see cref="SearchArchiveQuery"/>.</summary>
/// <param name="meetings">The meetings.</param>
/// <param name="agendaItems">The agenda items.</param>
/// <param name="participants">The participants.</param>
/// <param name="minutes">The minutes.</param>
/// <param name="protocol">The protocol register.</param>
public sealed class SearchArchiveQueryHandler(
    IRepository<AssociationMeeting> meetings,
    IRepository<AssociationMeetingAgendaItem> agendaItems,
    IRepository<AssociationMeetingParticipant> participants,
    IRepository<AssociationMinutes> minutes,
    IRepository<AssociationProtocolEntry> protocol)
    : IRequestHandler<SearchArchiveQuery, IReadOnlyList<ArchiveEntryDto>>
{
    private const int Limit = 200;

    /// <inheritdoc/>
    public Task<IReadOnlyList<ArchiveEntryDto>> Handle(SearchArchiveQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateOnly? Day(DateTime? instant) => instant is { } value ? DateOnly.FromDateTime(value) : null;

    private async Task<IReadOnlyList<ArchiveEntryDto>> HandleCoreAsync(SearchArchiveQuery request, CancellationToken cancellationToken)
    {
        var term = request.Text?.Trim().ToLowerInvariant() ?? string.Empty;
        var query = meetings.Query();
        if (request.From is { } from)
        {
            var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(m => m.ScheduledAt >= start);
        }

        if (request.To is { } to)
        {
            var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(m => m.ScheduledAt < end);
        }

        if (!string.IsNullOrEmpty(request.Body))
        {
            query = query.Where(m => m.Body == request.Body);
        }

        if (request.MemberId is { } memberId)
        {
            var called = participants.Query().Where(p => p.MemberId == memberId);
            query = query.Where(m => called.Any(p => p.MeetingId == m.Id));
        }

        if (term.Length > 0)
        {
            var items = agendaItems.Query();
#pragma warning disable CA1304, CA1311, CA1862, MA0011 // Translated to lower() by the database.
            query = query.Where(m => m.Title.ToLower().Contains(term)
                || (m.Subject ?? string.Empty).ToLower().Contains(term)
                || items.Any(i => i.MeetingId == m.Id && i.Title.ToLower().Contains(term)));
#pragma warning restore CA1304, CA1311, CA1862, MA0011
        }

        var found = query.OrderByDescending(m => m.ScheduledAt).Take(Limit).ToArray();
        var ids = found.Select(m => m.Id).ToList();
        var records = await minutes.ListAsync(r => ids.Contains(r.MeetingId), cancellationToken).ConfigureAwait(false);
        var results = new List<ArchiveEntryDto>();
        foreach (var meeting in found)
        {
            results.Add(new ArchiveEntryDto("meeting", meeting.Id, Day(meeting.ScheduledAt), meeting.Title, meeting.Body));
            var record = records.FirstOrDefault(r => r.MeetingId == meeting.Id);
            if (record is not null)
            {
                results.Add(new ArchiveEntryDto("minutes", record.Id, Day(record.ApprovedAt), record.Title, record.Number));
            }
        }

        // The protocol register has no body and no participants.
        if (request.MemberId is not null || !string.IsNullOrEmpty(request.Body))
        {
            return results;
        }

        var entries = protocol.Query();
        if (request.From is { } registeredFrom)
        {
            entries = entries.Where(e => e.RegisteredOn >= registeredFrom);
        }

        if (request.To is { } registeredTo)
        {
            entries = entries.Where(e => e.RegisteredOn <= registeredTo);
        }

        if (term.Length > 0)
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011 // Translated to lower() by the database.
            entries = entries.Where(e => e.Subject.ToLower().Contains(term)
                || (e.Category ?? string.Empty).ToLower().Contains(term)
                || e.Number.ToLower().Contains(term));
#pragma warning restore CA1304, CA1311, CA1862, MA0011
        }

        results.AddRange(entries.OrderByDescending(e => e.RegisteredOn).Take(Limit).ToList()
            .Select(e => new ArchiveEntryDto("protocol", e.Id, e.RegisteredOn, e.Subject, e.Number)));
        return results;
    }
}
