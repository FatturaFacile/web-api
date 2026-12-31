// <copyright file="RevokeMeetingProxyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="RevokeMeetingProxyCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="participants">The participants.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevokeMeetingProxyCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeetingParticipant> participants,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RevokeMeetingProxyCommand, MeetingParticipantDto>
{
    /// <inheritdoc/>
    public Task<MeetingParticipantDto> Handle(RevokeMeetingProxyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MeetingParticipantDto> HandleCoreAsync(RevokeMeetingProxyCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var participant = await participants.GetByIdAsync(request.ParticipantId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Participant not found.");
        participant.ProxyHolderId = null;
        participants.Update(participant);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new MeetingParticipantDto(
            participant.Id,
            participant.MeetingId,
            participant.MemberId,
            participant.IsEligibleVoter,
            participant.Attendance,
            participant.AttendanceRecordedAt,
            participant.ProxyHolderId);
    }
}
