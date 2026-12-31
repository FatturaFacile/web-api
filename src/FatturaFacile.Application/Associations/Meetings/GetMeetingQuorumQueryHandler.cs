// <copyright file="GetMeetingQuorumQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="GetMeetingQuorumQuery"/>.</summary>
/// <remarks>Eligible voters, attendance and proxies against the percentage of the call.</remarks>
/// <param name="gate">The capabilities.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="participants">The participants.</param>
public sealed class GetMeetingQuorumQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeeting> meetings,
    IRepository<AssociationMeetingParticipant> participants)
    : IRequestHandler<GetMeetingQuorumQuery, MeetingQuorumDto>
{
    /// <inheritdoc/>
    public Task<MeetingQuorumDto> Handle(GetMeetingQuorumQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MeetingQuorumDto> HandleCoreAsync(GetMeetingQuorumQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var meeting = await MeetingRules.RequireAsync(meetings, request.MeetingId, cancellationToken).ConfigureAwait(false);
        var rows = await participants.ListAsync(p => p.MeetingId == meeting.Id, cancellationToken).ConfigureAwait(false);
        return MeetingQuorum.Compute(meeting, rows, string.Equals(request.Call, "first", StringComparison.Ordinal) || string.Equals(request.Call, "second", StringComparison.Ordinal) ? request.Call : null);
    }
}
