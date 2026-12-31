// <copyright file="RemoveMeetingParticipantCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="RemoveMeetingParticipantCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="participants">The participants.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemoveMeetingParticipantCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeetingParticipant> participants,
    IRepository<AssociationMeeting> meetings,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveMeetingParticipantCommand>
{
    /// <inheritdoc/>
    public Task Handle(RemoveMeetingParticipantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(RemoveMeetingParticipantCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var participant = await participants.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Participant not found.");
        var meeting = await meetings.GetByIdAsync(participant.MeetingId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Meeting not found.");
        if (meeting.Status is not ("draft" or "convened"))
        {
            throw AssociationErrors.Conflict("association_governance.meeting_locked", "The meeting can no longer be changed.");
        }

        if (await participants.AnyAsync(p => p.ProxyHolderId == participant.Id, cancellationToken).ConfigureAwait(false))
        {
            throw AssociationErrors.Conflict("association_governance.participant_holds_proxies", "Revoke the proxies this participant holds first.");
        }

        participants.Remove(participant);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
