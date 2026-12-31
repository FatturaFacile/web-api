// <copyright file="GetMeetingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="GetMeetingQuery"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="items">The agenda.</param>
/// <param name="attachments">The attachments.</param>
/// <param name="participants">The participants.</param>
/// <param name="roster">The names of the participants.</param>
public sealed class GetMeetingQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeeting> meetings,
    IRepository<AssociationMeetingAgendaItem> items,
    IRepository<AssociationMeetingAttachment> attachments,
    IRepository<AssociationMeetingParticipant> participants,
    MeetingRoster roster)
    : IRequestHandler<GetMeetingQuery, MeetingDto>
{
    /// <inheritdoc/>
    public Task<MeetingDto> Handle(GetMeetingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MeetingDto> HandleCoreAsync(GetMeetingQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var meeting = await MeetingRules.RequireAsync(meetings, request.Id, cancellationToken).ConfigureAwait(false);
        var agenda = await items.ListAsync(i => i.MeetingId == meeting.Id, cancellationToken).ConfigureAwait(false);
        var files = await attachments.ListAsync(a => a.MeetingId == meeting.Id, cancellationToken).ConfigureAwait(false);
        var rows = await participants.ListAsync(p => p.MeetingId == meeting.Id, cancellationToken).ConfigureAwait(false);
        return MeetingMapping.ToDto(meeting) with
        {
            AgendaItems = [.. agenda.OrderBy(i => i.Position).Select(MeetingMapping.ToDto)],
            Attachments = [.. files.OrderBy(a => a.CreatedAt).Select(MeetingMapping.ToDto)],
            Participants = await roster.ReadAsync(meeting.Id, cancellationToken).ConfigureAwait(false),
            Quorum = MeetingQuorum.Compute(meeting, rows),
        };
    }
}
