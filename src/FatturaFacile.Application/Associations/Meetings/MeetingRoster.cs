// <copyright file="MeetingRoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Reads the participants of a meeting with their names.</summary>
/// <param name="participants">The participants.</param>
/// <param name="members">The members.</param>
/// <param name="contacts">The contacts.</param>
public sealed class MeetingRoster(
    IRepository<AssociationMeetingParticipant> participants,
    IRepository<AssociationMember> members,
    IRepository<Contact> contacts)
{
    /// <summary>Reads the participants in the order they were called.</summary>
    /// <param name="meetingId">The meeting.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The participants.</returns>
    public async Task<IReadOnlyList<MeetingRosterEntryDto>> ReadAsync(Guid meetingId, CancellationToken cancellationToken)
    {
        var rows = await participants.ListAsync(p => p.MeetingId == meetingId, cancellationToken).ConfigureAwait(false);
        var names = await NamesAsync([.. rows.Select(p => p.MemberId)], cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.OrderBy(p => p.CreatedAt).ThenBy(p => p.Id).Select(p => new MeetingRosterEntryDto(
                p.Id,
                p.MemberId,
                names.GetValueOrDefault(p.MemberId, string.Empty),
                p.IsEligibleVoter,
                p.Attendance,
                p.AttendanceRecordedAt,
                p.ProxyHolderId)),
        ];
    }

    private async Task<Dictionary<Guid, string>> NamesAsync(List<Guid> memberIds, CancellationToken cancellationToken)
    {
        if (memberIds.Count == 0)
        {
            return [];
        }

        var people = await members.ListAsync(m => memberIds.Contains(m.Id), cancellationToken).ConfigureAwait(false);
        var contactIds = people.Select(m => m.ContactId).ToList();
        var records = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => c.DisplayName);
        return people.ToDictionary(m => m.Id, m => records.GetValueOrDefault(m.ContactId, string.Empty));
    }
}
