// <copyright file="CloseMeetingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="CloseMeetingCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloseMeetingCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeeting> meetings,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CloseMeetingCommand, MeetingDto>
{
    /// <inheritdoc/>
    public Task<MeetingDto> Handle(CloseMeetingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MeetingDto> HandleCoreAsync(CloseMeetingCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var meeting = await MeetingRules.RequireAsync(meetings, request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(meeting.Status, MeetingRules.Held, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("association_governance.meeting_not_held", "The meeting is not in session.");
        }

        meeting.Status = MeetingRules.Closed;
        meeting.ClosedAt = timeProvider.GetUtcNow().UtcDateTime;
        meetings.Update(meeting);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MeetingMapping.ToDto(meeting);
    }
}
