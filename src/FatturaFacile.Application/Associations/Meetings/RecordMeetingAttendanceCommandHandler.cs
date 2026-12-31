// <copyright file="RecordMeetingAttendanceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="RecordMeetingAttendanceCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="participants">The participants.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordMeetingAttendanceCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeeting> meetings,
    IRepository<AssociationMeetingParticipant> participants,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordMeetingAttendanceCommand, MeetingQuorumDto>
{
    /// <inheritdoc/>
    public Task<MeetingQuorumDto> Handle(RecordMeetingAttendanceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MeetingQuorumDto> HandleCoreAsync(RecordMeetingAttendanceCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var meeting = await MeetingRules.RequireAsync(meetings, request.MeetingId, cancellationToken).ConfigureAwait(false);
        if (!MeetingRules.IsIn(meeting.Status, MeetingRules.Convened, MeetingRules.Held))
        {
            throw AssociationErrors.Conflict("association_governance.meeting_not_convened", "The meeting has not been convened.");
        }

        var rows = await participants.ListAsync(p => p.MeetingId == meeting.Id, cancellationToken).ConfigureAwait(false);
        var byId = rows.ToDictionary(p => p.Id);
        var now = timeProvider.GetUtcNow().UtcDateTime;
        foreach (var entry in request.Entries!)
        {
            var participant = byId.GetValueOrDefault(entry.ParticipantId)
                ?? throw AssociationErrors.NotFound("Participant not found.");
            participant.Attendance = entry.Attendance!;
            participant.AttendanceRecordedAt = now;
            if (MeetingQuorum.IsAttending(participant.Attendance))
            {
                participant.ProxyHolderId = null;
            }

            participants.Update(participant);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MeetingQuorum.Compute(meeting, rows);
    }
}
