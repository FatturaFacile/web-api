// <copyright file="HoldMeetingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="HoldMeetingCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="participants">The participants.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class HoldMeetingCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeeting> meetings,
    IRepository<AssociationMeetingParticipant> participants,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<HoldMeetingCommand, MeetingDto>
{
    /// <inheritdoc/>
    public Task<MeetingDto> Handle(HoldMeetingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MeetingDto> HandleCoreAsync(HoldMeetingCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var meeting = await MeetingRules.RequireAsync(meetings, request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(meeting.Status, MeetingRules.Convened, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("association_governance.meeting_not_convened", "The meeting has not been convened.");
        }

        var rows = await participants.ListAsync(p => p.MeetingId == meeting.Id, cancellationToken).ConfigureAwait(false);
        var quorum = MeetingQuorum.Compute(meeting, rows, request.Call);
        if (!quorum.Reached)
        {
            throw new BusinessRuleViolationException(
                "association_governance.quorum_not_reached",
                "Quorum not reached.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["counted"] = quorum.Counted, ["required"] = quorum.Required ?? 1 });
        }

        meeting.Status = MeetingRules.Held;
        meeting.HeldAt = timeProvider.GetUtcNow().UtcDateTime;
        meeting.HeldOnCall = request.Call;
        meetings.Update(meeting);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MeetingMapping.ToDto(meeting);
    }
}
